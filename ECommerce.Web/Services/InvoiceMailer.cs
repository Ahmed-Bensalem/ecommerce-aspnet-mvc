using System.Text.Encodings.Web;
using System.Threading.Channels;
using ECommerce.Web.Data;
using ECommerce.Web.Helpers;
using ECommerce.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Web.Services;

public interface IInvoiceMailQueue
{
    void Enqueue(int orderId);
}

// Orders go in a queue and a background worker sends them,
// so checkout stays fast and doesn't break if the mail server is down.
public class InvoiceMailQueue : IInvoiceMailQueue
{
    private readonly Channel<int> channel = Channel.CreateUnbounded<int>();

    public void Enqueue(int orderId) => channel.Writer.TryWrite(orderId);

    public IAsyncEnumerable<int> ReadAllAsync(CancellationToken ct) => channel.Reader.ReadAllAsync(ct);
}

public class InvoiceMailWorker(
    InvoiceMailQueue queue,
    IServiceScopeFactory scopes,
    ILogger<InvoiceMailWorker> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var orderId in queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                await SendAsync(orderId, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                log.LogError(ex, "Invoice email failed for order {OrderId}", orderId);
            }
        }
    }

    private async Task SendAsync(int orderId, CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var invoices = scope.ServiceProvider.GetRequiredService<IInvoiceService>();
        var sender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

        var order = await db.Orders
            .Include(o => o.Items)
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.Id == orderId, ct);
        if (order?.User?.Email == null) return;

        var pdf = invoices.Generate(order);
        await sender.SendAsync(new EmailMessage(
            order.User.Email,
            order.User.FullName,
            $"Votre facture {order.OrderNumber}",
            InvoiceEmail.Body(order),
            [new EmailAttachment(invoices.FileName(order), pdf, "application/pdf")]), ct);

        order.InvoiceSentAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }
}

public static class InvoiceEmail
{
    private static string E(string s) => HtmlEncoder.Default.Encode(s);

    public static string Body(Order o)
    {
        var rows = string.Concat(o.Items.Select(i => $"""
            <tr>
              <td style="padding:8px;border-bottom:1px solid #eee">{i.Quantity} × {E(i.ProductName)}</td>
              <td style="padding:8px;border-bottom:1px solid #eee;text-align:right;white-space:nowrap">{E(i.LineTotal.ToDt())}</td>
            </tr>
            """));

        var shipping = o.ShippingCost == 0 ? "Gratuite" : o.ShippingCost.ToDt();

        return $"""
            <div style="font-family:Segoe UI,Arial,sans-serif;max-width:560px;margin:auto;color:#1f2937">
              <h2 style="color:#2f6fed;margin-bottom:4px">MaBoutique</h2>
              <p>Bonjour {E(o.User!.FirstName)},</p>
              <p>Merci pour votre commande <b>{E(o.OrderNumber)}</b>. Vous trouverez votre facture en pièce jointe.</p>
              <table style="width:100%;border-collapse:collapse;font-size:14px">
                {rows}
                <tr><td style="padding:8px">Livraison</td><td style="padding:8px;text-align:right">{E(shipping)}</td></tr>
                <tr><td style="padding:8px;font-weight:bold">Total</td><td style="padding:8px;text-align:right;font-weight:bold;color:#2f6fed;white-space:nowrap">{E(o.Total.ToDt())}</td></tr>
              </table>
              <p style="margin-top:16px">Livraison à : {E(o.ShippingAddress)}, {E(o.ShippingPostalCode)} {E(o.ShippingCity)}</p>
              <p>À bientôt,<br>L'équipe MaBoutique</p>
            </div>
            """;
    }
}
