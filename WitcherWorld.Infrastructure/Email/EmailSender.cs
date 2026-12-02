using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using WitcherWorld.Application.Interfaces.Services;

namespace WitcherWorld.Infrastructure.Email;

public class EmailSender : IEmailSender
{
    private readonly EmailSettings _settings;

    public EmailSender(IOptions<EmailSettings> options)
    {
        _settings = options.Value;
    }

    public async Task SendEmailAsync(
        string recipientEmail,
        string subject,
        string message)
    {
        var email = new MimeMessage();

        email.From.Add(
            new MailboxAddress("WitcherWorld", _settings.Email));

        email.To.Add(
            MailboxAddress.Parse(recipientEmail));

        email.Subject = subject;

        var bodyBuilder = new BodyBuilder
        {
            HtmlBody = message
        };

        email.Body = bodyBuilder.ToMessageBody();

        using var smtp = new SmtpClient();

        await smtp.ConnectAsync(
            _settings.SmtpServer,
            _settings.Port,
            SecureSocketOptions.StartTls);

        await smtp.AuthenticateAsync(
            _settings.Email,
            _settings.Password);

        await smtp.SendAsync(email);

        await smtp.DisconnectAsync(true);
    }
}