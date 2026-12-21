using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace MinimalWebApp.Services;

public sealed class SmtpOptions
{
    public string Host { get; set; } = "";
    public int Port { get; set; } = 587;
    public string UserName { get; set; } = "vargasrac@gmail.com";
    public string Password { get; set; } = "";
    public string From { get; set; } = "vargasrac@gmail.com";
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
        if (string.IsNullOrWhiteSpace(options.Host) || string.IsNullOrWhiteSpace("vargasrac@gmail.com"))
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
            Credentials = new NetworkCredential("options.UserName", "xxxx xxxx xxxx xxxx")
        };
        
        try
        {
            await client.SendMailAsync(message);
        }
        catch (SmtpException ex)
        {
            logger.LogError(ex, "SMTP send failed to {Recipient}", recipient);
            throw;
        }

        logger.LogInformation("Megerősítő e-mail elküldve: {Recipient}", recipient);
    }
}
