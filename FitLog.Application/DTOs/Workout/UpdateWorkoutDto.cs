
using Microsoft.AspNetCore.Http;

namespace FitLog.Application.DTOs.Workout;

public class UpdateWorkoutDto
{
    public string? Description { get; set; }
    public TimeSpan? Duration { get; set; }
    public double? Distance {  get; set; }
    public double? WeightKg { get; set; }
    public int? Reps { get; set; }
    public int? Sets { get; set; }
    public double? DistanceMeters { get; set; }
    public string? FocusArea { get; set; }
    public string? CustomStat { get; set; }
    public IFormFile? Photo {  get; set; }
    public IFormFile? Video { get; set; }
    public bool RemovePhoto { get; set; }
    public bool RemoveVideo { get; set; }
}
