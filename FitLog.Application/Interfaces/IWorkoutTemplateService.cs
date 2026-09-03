using FitLog.Application.DTOs.Workout;
using FitLog.Application.DTOs.WorkoutTemplate;

namespace FitLog.Application.Interfaces;

public interface IWorkoutTemplateService
{
    Task<WorkoutTemplateResponseDto> CreateAsync(string userId, CreateWorkoutTemplateDto dto);
    Task<IEnumerable<WorkoutTemplateResponseDto>> GetUserTemplatesAsync(string userId);
    Task DeleteAsync(string templateId, string userId);
    Task<WorkoutResponseDto> CreateWorkoutFromTemplateAsync(string userId, string templateId);
}
