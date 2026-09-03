namespace FitLog.Application.DTOs.Achievement;

public class AchievementResponseDto
{
    public string Key { get; set; } = string.Empty;
    public string Sport { get; set; } = string.Empty;
    public string Tier { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Threshold { get; set; }
    public string Unit { get; set; } = string.Empty;
    public bool IsUnlocked { get; set; }
    public double CurrentProgress { get; set; }
    public DateTime? UnlockedAt { get; set; }
}
