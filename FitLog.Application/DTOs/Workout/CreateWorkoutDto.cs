using FitLog.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace FitLog.Application.DTOs.Workout
{
    public class CreateWorkoutDto
    {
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
        public IFormFile? Photo { get; set; }
        public IFormFile? Video { get; set; }
        public List<string>? Tags { get; set; }
        public IFormFile? GpxFile {  get; set; }
    }
}
