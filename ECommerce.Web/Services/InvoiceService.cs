using ECommerce.Web.Helpers;
using ECommerce.Web.Models;
using Microsoft.Extensions.Options;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ECommerce.Web.Services;

public interface IInvoiceService
{
    byte[] Generate(Order order);
    string FileName(Order order);
}

public class InvoiceService(IOptions<ShopSettings> options) : IInvoiceService
{
    private const string Blue = "#2F6FED";
    private readonly ShopSettings shop = options.Value;

    public string FileName(Order order) => $"Facture-{order.OrderNumber}.pdf";

    // Expects the order loaded with its Items and User.
    public byte[] Generate(Order order) =>
        Document.Create(doc => doc.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(40);
            page.DefaultTextStyle(t => t.FontSize(10).FontColor(Colors.Grey.Darken4));

            page.Header().Element(c => Header(c, order));
            page.Content().PaddingVertical(25).Element(c => Content(c, order));
            page.Footer().AlignCenter().Text(t =>
            {
                t.DefaultTextStyle(s => s.FontSize(8).FontColor(Colors.Grey.Medium));
                t.Span($"{shop.Name} · Page ");
                t.CurrentPageNumber();
                t.Span(" / ");
                t.TotalPages();
            });
        })).GeneratePdf();

    private void Header(IContainer c, Order order)
    {
        c.Row(row =>
        {
            row.RelativeItem().Column(col =>
            {
                col.Item().Text(shop.Name).FontSize(22).Bold().FontColor(Blue);
                col.Item().Text($"{shop.Address}, {shop.City}");
                col.Item().Text(shop.Email);
                col.Item().Text($"Tél : {shop.Phone}");
            });

            row.ConstantItem(200).AlignRight().Column(col =>
            {
                col.Item().AlignRight().Text("FACTURE").FontSize(18).Bold();
                col.Item().AlignRight().Text($"N° {order.OrderNumber}");
                col.Item().AlignRight().Text($"Date : {order.OrderDate.ToFrDate()}");
                col.Item().AlignRight().Text($"Statut : {order.Status.DisplayName()}");
            });
        });
    }

    private static void Content(IContainer c, Order order)
    {
        c.Column(col =>
        {
            col.Spacing(20);

            col.Item().Row(row =>
            {
                row.RelativeItem().Element(Box).Column(b =>
                {
                    b.Item().Text("Client").Bold().FontColor(Blue);
                    b.Item().Text(order.User?.FullName ?? order.ShippingFullName);
                    b.Item().Text(order.User?.Email ?? "");
                });
                row.ConstantItem(20);
                row.RelativeItem().Element(Box).Column(b =>
                {
                    b.Item().Text("Livraison").Bold().FontColor(Blue);
                    b.Item().Text(order.ShippingFullName);
                    b.Item().Text(order.ShippingAddress);
                    b.Item().Text($"{order.ShippingPostalCode} {order.ShippingCity}");
                    b.Item().Text($"Tél : {order.ShippingPhone}");
                });
            });

            col.Item().Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn(5);
                    cols.RelativeColumn(2);
                    cols.RelativeColumn(1);
                    cols.RelativeColumn(2);
                });

                table.Header(h =>
                {
                    foreach (var (title, right) in new[] { ("Produit", false), ("Prix unitaire", true), ("Qté", true), ("Total", true) })
                    {
                        var cell = h.Cell().Background(Blue).Padding(6);
                        (right ? cell.AlignRight() : cell).Text(title).Bold().FontColor(Colors.White);
                    }
                });

                var i = 0;
                foreach (var item in order.Items)
                {
                    var bg = i++ % 2 == 0 ? Colors.White : Colors.Grey.Lighten4;
                    table.Cell().Background(bg).Padding(6).Text(item.ProductName);
                    table.Cell().Background(bg).Padding(6).AlignRight().Text(item.UnitPrice.ToDt());
                    table.Cell().Background(bg).Padding(6).AlignRight().Text(item.Quantity.ToString());
                    table.Cell().Background(bg).Padding(6).AlignRight().Text(item.LineTotal.ToDt());
                }
            });

            col.Item().AlignRight().Width(230).Column(t =>
            {
                void Line(string label, string value, bool bold = false)
                {
                    t.Item().PaddingVertical(2).Row(r =>
                    {
                        var l = r.RelativeItem().Text(label);
                        var v = r.RelativeItem().AlignRight().Text(value);
                        if (bold) { l.Bold().FontSize(12); v.Bold().FontSize(12).FontColor(Blue); }
                    });
                }

                Line("Sous-total", order.Subtotal.ToDt());
                Line("Livraison", order.ShippingCost == 0 ? "Gratuite" : order.ShippingCost.ToDt());
                t.Item().PaddingVertical(4).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                Line("Total", order.Total.ToDt(), bold: true);
            });

            col.Item().Text($"Paiement : {order.PaymentMethod.DisplayName()}").FontColor(Colors.Grey.Darken1);
        });
    }

    private static IContainer Box(IContainer c) =>
        c.Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10);
}
