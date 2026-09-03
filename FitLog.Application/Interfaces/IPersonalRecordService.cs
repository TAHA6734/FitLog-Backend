using FitLog.Application.DTOs.PersonalRecord;
using FitLog.Domain.Entities;

namespace FitLog.Application.Interfaces;

public interface IPersonalRecordService 
{
    Task<PersonalRecordResponseDto?> CheckAndUpdateRecordAsync(string userId, Workout workout);
    Task<IEnumerable<PersonalRecordResponseDto>> GetUserRecordsAsync(string userId);
}
