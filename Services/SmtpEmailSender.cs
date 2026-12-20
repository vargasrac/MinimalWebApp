using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace MinimalWebApp.Services;

public sealed class SmtpOptions
{
    public string Host { get; set; } = "";
    public int Port { get; set; } = 587;
    public string UserName { get; set; } = "";
    public string Password { get; set; } = "";
    public string From { get; set; } = "";
    public bool EnableSsl { get; set; } = true;
}

public interface IEmailSenderService
{
    Task SendConfirmationEmailAsync(string recipient, string confirmationLink);
}

public sealed class SmtpEmailSender(IOptions<SmtpOptions> options, ILogger<SmtpEmailSender> logger) : IEmailSenderService
{
    private readonly SmtpOptions options = options.Value;

    public async Task SendConfirmationEmailAsync(string recipient, string confirmationLink)
    {
        if (string.IsNullOrWhiteSpace(options.Host) || string.IsNullOrWhiteSpace(options.From))
        {
            throw new InvalidOperationException("Az SMTP beállítások hiányoznak.");
        }

        using var message = new MailMessage(options.From, recipient)
        {
            Subject = "E-mail cím megerősítése",
            Body = $"A regisztráció befejezéséhez kattints erre a linkre:\n\n{confirmationLink}",
            IsBodyHtml = false
        };
        using var client = new SmtpClient(options.Host, options.Port)
        {
            EnableSsl = options.EnableSsl,
            Credentials = new NetworkCredential(options.UserName, options.Password)
        };

        await client.SendMailAsync(message);
        logger.LogInformation("Megerősítő e-mail elküldve: {Recipient}", recipient);
    }
}
