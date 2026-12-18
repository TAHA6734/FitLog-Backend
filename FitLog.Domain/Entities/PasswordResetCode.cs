using Visus.Cuid;

namespace FitLog.Domain.Entities;

public class PasswordResetCode
{
    public string Id { get; set; } = new Cuid2().ToString();
    public string UserId { get; set; } = string.Empty;
    public User User { get; set; } = null!;
    public string Code { get; set; } = string.Empty;
    public int FailedAttempts { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; }= false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
