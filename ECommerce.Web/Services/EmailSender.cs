using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace ECommerce.Web.Services;

public class EmailSettings
{
    // "Folder" writes .eml files to disk (no server needed), "Smtp" really sends.
    public string Mode { get; set; } = "Folder";
    public string FolderPath { get; set; } = "emails";

    public string Host { get; set; } = "";
    public int Port { get; set; } = 587;
    public string? User { get; set; }
    public string? Password { get; set; }

    public string FromName { get; set; } = "MaBoutique";
    public string FromAddress { get; set; } = "no-reply@maboutique.test";

    public bool UseSmtp => Mode.Equals("Smtp", StringComparison.OrdinalIgnoreCase) && Host != "";
}

public record EmailAttachment(string FileName, byte[] Content, string ContentType);

public record EmailMessage(string To, string ToName, string Subject, string HtmlBody, List<EmailAttachment> Attachments);

public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken ct = default);
}

public class EmailSender(IOptions<EmailSettings> options, IWebHostEnvironment env, ILogger<EmailSender> log) : IEmailSender
{
    private readonly EmailSettings settings = options.Value;

    public async Task SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        var mime = Build(message);

        if (!settings.UseSmtp)
        {
            var dir = Path.Combine(env.ContentRootPath, settings.FolderPath);
            Directory.CreateDirectory(dir);
            var file = Path.Combine(dir, $"{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid().ToString()[..6]}.eml");
            await mime.WriteToAsync(file, ct);
            log.LogInformation("Email to {To} saved to {File}", message.To, file);
            return;
        }

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(settings.Host, settings.Port, SecureSocketOptions.Auto, ct);
        if (!string.IsNullOrEmpty(settings.User))
            await smtp.AuthenticateAsync(settings.User, settings.Password ?? "", ct);
        await smtp.SendAsync(new SmtpSendRequest(mime), ct);
        await smtp.DisconnectAsync(true, ct);
        log.LogInformation("Email sent to {To} via {Host}", message.To, settings.Host);
    }

    private MimeMessage Build(EmailMessage m)
    {
        var mime = new MimeMessage();
        mime.From.Add(new MailboxAddress(settings.FromName, settings.FromAddress));
        mime.To.Add(new MailboxAddress(m.ToName, m.To));
        mime.Subject = m.Subject;

        var body = new BodyBuilder { HtmlBody = m.HtmlBody };
        foreach (var a in m.Attachments)
            body.Attachments.Add(a.FileName, a.Content, ContentType.Parse(a.ContentType));

        mime.Body = body.ToMessageBody();
        return mime;
    }
}
