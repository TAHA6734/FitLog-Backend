using FitLog.Application.DTOs.Repost;
using FitLog.Application.DTOs.Workout;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Exceptions;
using FitLog.Domain.Interfaces;
using AutoMapper;

namespace FitLog.Application.Services;

public class RepostService : IRepostService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RepostService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<RepostResponseDto> CreateAsync(string userId, string workoutId, CreateRepostDto dto)
    {
        var workout = await _unitOfWork.Workouts.GetWithDetailsAsync(workoutId);
        if (workout == null)
            throw new NotFoundException("Workout", workoutId);

        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User", userId);

        var allReposts = await _unitOfWork.Reposts.GetAllAsync();
        var alreadyReposted = allReposts.Any(r => r.UserId == userId && r.WorkoutId == workoutId);
        if (alreadyReposted)
            throw new ValidationException("Bu antrenmanı zaten paylaştınız.");

        var repost = new Repost
        {
            UserId = userId,
            WorkoutId = workoutId,
            Note = dto.Note
        };

        await _unitOfWork.Reposts.AddAsync(repost);
        await _unitOfWork.SaveChangesAsync();

        return new RepostResponseDto
        {
            Id = repost.Id,
            UserId = user.Id,
            Username = user.Username,
            UserProfilePhotoUrl = user.ProfilePhotoUrl,
            Note = repost.Note,
            Workout = _mapper.Map<WorkoutResponseDto>(workout),
            CreatedAt = repost.CreatedAt
        };
    }

    public async Task DeleteAsync(string repostId, string userId)
    {
        var repost = await _unitOfWork.Reposts.GetByIdAsync(repostId);
        if (repost == null)
            throw new NotFoundException("Repost", repostId);

        if (repost.UserId != userId)
            throw new UnauthorizedActionException("Bu paylaşımı silme yetkiniz yok.");

        _unitOfWork.Reposts.Delete(repost);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<RepostResponseDto>> GetUserRepostsAsync(string userId)
    {
        var allReposts = await _unitOfWork.Reposts.GetAllAsync();
        var userReposts = allReposts.Where(r => r.UserId == userId);

        var result = new List<RepostResponseDto>();
        foreach (var repost in userReposts)
        {
            var workout = await _unitOfWork.Workouts.GetWithDetailsAsync(repost.WorkoutId);
            var user = await _unitOfWork.Users.GetByIdAsync(repost.UserId);

            if (workout != null && user != null)
            {
                result.Add(new RepostResponseDto
                {
                    Id = repost.Id,
                    UserId = user.Id,
                    Username = user.Username,
                    UserProfilePhotoUrl = user.ProfilePhotoUrl,
                    Note = repost.Note,
                    Workout = _mapper.Map<WorkoutResponseDto>(workout),
                    CreatedAt = repost.CreatedAt
                });
            }
        }

        return result.OrderByDescending(r => r.CreatedAt);
    }

    public async Task<IEnumerable<RepostResponseDto>> GetFeedRepostsAsync(string userId)
    {
        var followingIds = await _unitOfWork.Follows.GetFollowingIdsAsync(userId);
        var allReposts = await _unitOfWork.Reposts.GetAllAsync();
        var relevantReposts = allReposts.Where(r => followingIds.Contains(r.UserId));

        var result = new List<RepostResponseDto>();
        foreach (var repost in relevantReposts)
        {
            var workout = await _unitOfWork.Workouts.GetWithDetailsAsync(repost.WorkoutId);
            var user = await _unitOfWork.Users.GetByIdAsync(repost.UserId);

            if (workout != null && user != null)
            {
                result.Add(new RepostResponseDto
                {
                    Id = repost.Id,
                    UserId = user.Id,
                    Username = user.Username,
                    UserProfilePhotoUrl = user.ProfilePhotoUrl,
                    Note = repost.Note,
                    Workout = _mapper.Map<WorkoutResponseDto>(workout),
                    CreatedAt = repost.CreatedAt
                });
            }
        }

        return result.OrderByDescending(r => r.CreatedAt);
    }
}
