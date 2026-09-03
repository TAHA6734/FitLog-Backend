using FitLog.Application.DTOs.PersonalRecord;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Interfaces;

namespace FitLog.Application.Services;

public class PersonalRecordService : IPersonalRecordService
{
    private readonly IUnitOfWork _unitOfWork;

    public PersonalRecordService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PersonalRecordResponseDto?> CheckAndUpdateRecordAsync(string userId, Workout workout)
    {
        // Şimdilik sadece mesafe bazlı rekor takip ediyoruz
        if (workout.Distance == null || workout.Distance <= 0)
            return null;

        var allRecords = await _unitOfWork.PersonalRecords.GetAllAsync();
        var existingRecord = allRecords.FirstOrDefault(pr => pr.UserId == userId && pr.Type == workout.Type);

        if (existingRecord == null)
        {
            // İlk kez bu spor türünde antrenman yapıyor, direkt rekor
            var newRecord = new PersonalRecord
            {
                UserId = userId,
                WorkoutId = workout.Id,
                Type = workout.Type,
                Value = workout.Distance.Value,
                AchievedAt = workout.CreatedAt
            };

            await _unitOfWork.PersonalRecords.AddAsync(newRecord);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(newRecord);
        }

        if (workout.Distance.Value > existingRecord.Value)
        {
            existingRecord.Value = workout.Distance.Value;
            existingRecord.WorkoutId = workout.Id;
            existingRecord.AchievedAt = workout.CreatedAt;

            _unitOfWork.PersonalRecords.Update(existingRecord);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(existingRecord);
        }

        // Rekor kırılmadı
        return null;
    }

    public async Task<IEnumerable<PersonalRecordResponseDto>> GetUserRecordsAsync(string userId)
    {
        var allRecords = await _unitOfWork.PersonalRecords.GetAllAsync();
        var userRecords = allRecords.Where(pr => pr.UserId == userId);

        return userRecords.Select(MapToDto);
    }

    private static PersonalRecordResponseDto MapToDto(PersonalRecord pr)
    {
        return new PersonalRecordResponseDto
        {
            Id = pr.Id,
            Type = pr.Type,
            Value = pr.Value,
            WorkoutId = pr.WorkoutId,
            AchievedAt = pr.AchievedAt
        };
    }
}
