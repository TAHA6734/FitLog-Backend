using FitLog.Application.DTOs.Workout;
using FitLog.Application.DTOs.WorkoutTemplate;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Exceptions;
using FitLog.Domain.Interfaces;

namespace FitLog.Application.Services;

public class WorkoutTemplateService : IWorkoutTemplateService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IWorkoutService _workoutService;

    public WorkoutTemplateService(IUnitOfWork unitOfWork, IWorkoutService workoutService)
    {
        _unitOfWork = unitOfWork;
        _workoutService = workoutService;
    }

    public async Task<WorkoutTemplateResponseDto> CreateAsync(string userId, CreateWorkoutTemplateDto dto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User", userId);

        var effectivelyPremium = user.IsPremium && (user.PremiumExpiresAt == null || user.PremiumExpiresAt > DateTime.UtcNow);
        if (!effectivelyPremium)
        {
            var allTemplates = await _unitOfWork.WorkoutTemplates.GetAllAsync();
            var myTemplateCount = allTemplates.Count(t => t.UserId == userId);
            if (myTemplateCount >= 3)
                throw new ValidationException("Ücretsiz hesaplar en fazla 3 şablon kaydedebilir. Sınırsız şablon için FitLog Pro'ya geç.");
        }



        var template = new WorkoutTemplate
        {
            UserId = userId,
            Name = dto.Name,
            Type = dto.Type,
            Description = dto.Description,
            Duration = dto.Duration,
            Distance = dto.Distance,
            WeightKg = dto.WeightKg,
            Reps = dto.Reps,
            Sets = dto.Sets,
            DistanceMeters = dto.DistanceMeters,
            FocusArea = dto.FocusArea,
            CustomStat = dto.CustomStat
        };

        await _unitOfWork.WorkoutTemplates.AddAsync(template);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(template);
    }

    public async Task<IEnumerable<WorkoutTemplateResponseDto>> GetUserTemplatesAsync(string userId)
    {
        var allTemplates = await _unitOfWork.WorkoutTemplates.GetAllAsync();
        var userTemplates = allTemplates.Where(t => t.UserId == userId);

        return userTemplates.Select(MapToDto);
    }

    public async Task DeleteAsync(string templateId, string userId)
    {
        var template = await _unitOfWork.WorkoutTemplates.GetByIdAsync(templateId);
        if (template == null)
            throw new NotFoundException("WorkoutTemplate", templateId);

        if (template.UserId != userId)
            throw new UnauthorizedActionException("Bu şablonu silme yetkiniz yok.");

        _unitOfWork.WorkoutTemplates.Delete(template);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<WorkoutResponseDto> CreateWorkoutFromTemplateAsync(string userId, string templateId)
    {
        var template = await _unitOfWork.WorkoutTemplates.GetByIdAsync(templateId);
        if (template == null)
            throw new NotFoundException("WorkoutTemplate", templateId);

        if (template.UserId != userId)
            throw new UnauthorizedActionException("Bu şablonu kullanma yetkiniz yok.");

        var createDto = new CreateWorkoutDto
        {
            Type = template.Type,
            Description = template.Description,
            Duration = template.Duration,
            Distance = template.Distance,
            WeightKg = template.WeightKg,
            Reps = template.Reps,
            Sets = template.Sets,
            DistanceMeters = template.DistanceMeters,
            FocusArea = template.FocusArea,
            CustomStat = template.CustomStat
        };

        return await _workoutService.CreateAsync(userId, createDto);
    }

    private static WorkoutTemplateResponseDto MapToDto(WorkoutTemplate t)
    {
        return new WorkoutTemplateResponseDto
        {
            Id = t.Id,
            Name = t.Name,
            Type = t.Type,
            Description = t.Description,
            Duration = t.Duration,
            Distance = t.Distance,
            WeightKg = t.WeightKg,
            Reps = t.Reps,
            Sets = t.Sets,
            DistanceMeters = t.DistanceMeters,
            FocusArea = t.FocusArea,
            CustomStat = t.CustomStat,
            CreatedAt = t.CreatedAt
        };
    }
}

