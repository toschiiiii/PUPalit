using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace PUPalit.Services;

public interface IEmailService
{
    Task SendAsync(string to, string subject, string htmlBody);
}

public class SmtpEmailService(IConfiguration config, ILogger<SmtpEmailService> logger) : IEmailService
{
    public async Task SendAsync(string to, string subject, string htmlBody)
    {
        var host = config["Smtp:Host"];
        if (string.IsNullOrWhiteSpace(host))
        {
            logger.LogWarning("SMTP not configured. Email to {To} | {Subject}\n{Body}", to, subject, htmlBody);
            return;
        }

        var smtpUser = config["Smtp:User"] ?? "";
        var smtpPassword = config["Smtp:Password"] ?? "";
        var fromAddress = config["Smtp:From"] ?? smtpUser;

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("PUPalit", fromAddress));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(host, config.GetValue("Smtp:Port", 587), SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(smtpUser, smtpPassword);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}