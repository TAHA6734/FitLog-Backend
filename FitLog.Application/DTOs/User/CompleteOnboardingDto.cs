using FitLog.Domain.Enums;

namespace FitLog.Application.DTOs.User;

public class CompleteOnboardingDto
{
    public List<WorkoutType> PreferredWorkoutTypes { get; set; } = new();
    public string? FitnessGoal { get; set; }
    public string? City { get; set; }
}
