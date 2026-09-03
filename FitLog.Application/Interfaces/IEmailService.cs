

namespace FitLog.Application.Interfaces;

public interface IEmailService
{
    Task SendPasswordResetCodeAsync(string toEmail, string username, string code);
}
