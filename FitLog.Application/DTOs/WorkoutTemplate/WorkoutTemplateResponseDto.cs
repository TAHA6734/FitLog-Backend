using FitLog.Domain.Enums;

namespace FitLog.Application.DTOs.WorkoutTemplate;

public class WorkoutTemplateResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public WorkoutType Type { get; set; }
    public string? Description { get; set; }
    public TimeSpan? Duration { get; set; }
    public double? Distance { get; set; }
    public double? WeightKg { get; set; }
    public int? Reps { get; set; }
    public int? Sets { get; set; }
    public double? DistanceMeters { get; set; }
    public string? FocusArea { get; set; }
    public string? CustomStat { get; set; }
    public DateTime CreatedAt { get; set; }
}
