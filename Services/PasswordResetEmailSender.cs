using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace Tambayan.Services;

public class EmailSettings
{
    public string? Host { get; set; }
    public int Port { get; set; } = 587;
    public string? Username { get; set; }
    public string? Password { get; set; }
    public bool EnableSsl { get; set; } = true;
    public string? FromEmail { get; set; }
    public string FromName { get; set; } = "Tambayan";

    public bool IsConfigured => !string.IsNullOrWhiteSpace(Host) && !string.IsNullOrWhiteSpace(FromEmail);
}

public interface IPasswordResetEmailSender
{
    // False when no SMTP server is set up yet (emails are only written to the log).
    bool IsConfigured { get; }

    Task SendAsync(string toEmail, string toName, string resetLink);
}

public class PasswordResetEmailSender(
    IOptions<EmailSettings> options,
    ILogger<PasswordResetEmailSender> logger) : IPasswordResetEmailSender
{
    private readonly EmailSettings _settings = options.Value;

    public bool IsConfigured => _settings.IsConfigured;

    public async Task SendAsync(string toEmail, string toName, string resetLink)
    {
        if (!IsConfigured)
        {
            // No SMTP yet: just log the link so you can test locally.
            logger.LogWarning("Email:Host is not configured. Password reset link for {Email}: {Link}", toEmail, resetLink);
            return;
        }

        var minutes = (int)PasswordResetTokenService.Lifetime.TotalMinutes;
        var safeName = WebUtility.HtmlEncode(toName);
        var safeLink = WebUtility.HtmlEncode(resetLink);

        using var message = new MailMessage
        {
            From = new MailAddress(_settings.FromEmail!, _settings.FromName),
            Subject = "Reset your Tambayan password",
            IsBodyHtml = true,
            Body = $"""
                <p>Hi {safeName},</p>
                <p>We got a request to reset your Tambayan password. Click the button below to choose a new one.
                   This link works for {minutes} minutes and can only be used once.</p>
                <p><a href="{safeLink}" style="display:inline-block;padding:10px 20px;background:#212529;color:#fff;
                   text-decoration:none;border-radius:6px;">Reset password</a></p>
                <p>Or paste this link into your browser:<br>{safeLink}</p>
                <p>If you didn't ask for this, you can ignore this email. Your password won't change.</p>
                """
        };
        message.To.Add(new MailAddress(toEmail, toName));

        using var client = new SmtpClient(_settings.Host!, _settings.Port)
        {
            EnableSsl = _settings.EnableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            Timeout = 15000
        };

        if (!string.IsNullOrWhiteSpace(_settings.Username))
            client.Credentials = new NetworkCredential(_settings.Username, _settings.Password);

        await client.SendMailAsync(message);
    }
}
