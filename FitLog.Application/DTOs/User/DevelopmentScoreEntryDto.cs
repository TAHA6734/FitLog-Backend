namespace FitLog.Application.DTOs.User;

public class DevelopmentScoreEntryDto
{
    public int Rank { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? ProfilePhotoUrl { get; set; }
    public double Score { get; set; }
    public double TotalDistanceKm { get; set; }
    public int ActiveDayCount { get; set; }
    public double PaceImprovement { get; set; }
    public double ElevationGainMeters { get; set; }
    public int SportVarietyCount { get; set; }
}