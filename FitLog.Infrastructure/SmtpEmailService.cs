using FitLog.Application.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace FitLog.Infrastructure.Email;

public class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public SmtpEmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendPasswordResetCodeAsync(string toEmail, string username, string code)
    {
        var smtpSettings = _configuration.GetSection("SmtpSettings");
        var safeUsername = System.Net.WebUtility.HtmlEncode(username);
        var safeCode = System.Net.WebUtility.HtmlEncode(code);

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("FitLog", smtpSettings["FromEmail"]));
        message.To.Add(new MailboxAddress(username, toEmail));
        message.Subject = "FitLog - Şifre Sıfırlama Kodu";

        message.Body = new TextPart("html")
        {
            Text = $@"
<div style='font-family: sans-serif; max-width: 480px; margin: 0 auto;'>
<h2 style='color: #10b981;'>FitLog Şifre Sıfırlama</h2>
<p>Merhaba {safeUsername},</p>
<p>Şifreni sıfırlamak için aşağıdaki kodu kullan:</p>
<div style='background: #0f172a; color: #10b981; font-size: 32px; font-weight: bold; padding: 20px; text-align: center; border-radius: 8px; letter-spacing: 8px; margin: 20px 0;'>
{safeCode}
</div>
<p>Bu kod 3 dakika içinde geçerliliğini yitirecek.</p>
<p>Bu isteği sen yapmadıysan bu e-postayı yok sayabilirsin.</p>
</div>"
        };

        using var client = new SmtpClient();
        await client.ConnectAsync(smtpSettings["Host"], int.Parse(smtpSettings["Port"] ?? "587"), SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(smtpSettings["FromEmail"], smtpSettings["AppPassword"]);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}
