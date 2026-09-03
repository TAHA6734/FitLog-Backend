using FitLog.Domain.Enums;

namespace FitLog.Application.DTOs.PersonalRecord;

public class PersonalRecordResponseDto
{
    public string Id { get; set; } = string.Empty;
    public WorkoutType Type { get; set; }
    public double Value { get; set; }
    public string WorkoutId { get; set; } = string.Empty;
    public DateTime AchievedAt { get; set; }
}
