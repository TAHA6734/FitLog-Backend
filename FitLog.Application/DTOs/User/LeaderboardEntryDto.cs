
namespace FitLog.Application.DTOs.User;

public class LeaderboardEntryDto
{
    public int Rank { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? ProfilePhotoUrl { get; set; }
    public double Value { get; set; }
}
