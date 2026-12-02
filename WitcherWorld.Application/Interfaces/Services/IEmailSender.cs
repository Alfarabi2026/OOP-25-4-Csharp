namespace WitcherWorld.Application.Interfaces.Services;

public interface IEmailSender
{
    Task SendEmailAsync(
        string recipientEmail,
        string subject,
        string message);
}