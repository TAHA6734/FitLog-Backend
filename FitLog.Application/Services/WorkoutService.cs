using AutoMapper;
using FitLog.Application.DTOs.Workout;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Enums;
using FitLog.Domain.Exceptions;
using FitLog.Domain.Interfaces;

namespace FitLog.Application.Services;

public class WorkoutService : IWorkoutService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IFileService _fileService;
    private readonly IPersonalRecordService _personalRecordService;
    private readonly IBlockService _blockService;
    private readonly IAchievementService _achievementService;

    public WorkoutService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IFileService fileService,
    IPersonalRecordService personalRecordService,
    IBlockService blockService,
    IAchievementService achievementService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _fileService = fileService;
        _personalRecordService = personalRecordService;
        _blockService = blockService;
        _achievementService = achievementService;
    }







    public async Task<WorkoutResponseDto> CreateAsync(string userId, CreateWorkoutDto dto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User", userId);

        string? photoUrl = null;
        if (dto.Photo != null)
        {
            photoUrl = await _fileService.SaveFileAsync(dto.Photo, "workouts");
        }

        string? videoUrl = null;
        if (dto.Video != null)
        {
            if (dto.Video.Length > 50 * 1024 * 1024)
                throw new ValidationException("Video boyutu 50MB'ı geçemez.");

            var allowedVideoTypes = new[] { "video/mp4", "video/quicktime", "video/webm" };
            if (!allowedVideoTypes.Contains(dto.Video.ContentType))
                throw new ValidationException("Desteklenmeyen video formatı. mp4, mov veya webm kullanın.");

            videoUrl = await _fileService.SaveFileAsync(dto.Video, "workouts");
        }

        var workout = new Workout
        {
            UserId = userId,
            Type = dto.Type,
            Description = dto.Description,
            Duration = dto.Duration,
            Distance = dto.Distance,
            WeightKg = dto.WeightKg,
            Reps = dto.Reps,
            Sets = dto.Sets,
            DistanceMeters = dto.DistanceMeters,
            FocusArea = dto.FocusArea,
            CustomStat = dto.CustomStat,
            PhotoUrl = photoUrl,
            VideoUrl = videoUrl
        };


        if (dto.GpxFile != null)
        {
            var coordinates = await GpxParser.ParseAsync(dto.GpxFile);
            workout.RouteCoordinates = System.Text.Json.JsonSerializer.Serialize(coordinates);
            workout.ElevationGainMeters = GpxParser.CalculateElevationGain(coordinates);
        }

        if (dto.Tags != null && dto.Tags.Any())
        {
            // Etiketler normalize edilir (boşluk temizleme + küçük harf) ve tekrar edenler atılır;
            // aksi halde "Koşu" ve "koşu" aynı kayıtta iki kez eklenmeye çalışılıp unique index hatası veriyordu.
            var normalizedTags = dto.Tags
                .Select(t => t?.Trim().TrimStart('#').ToLowerInvariant())
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Select(t => t!)
                .Distinct()
                .Take(10);

            foreach (var tagName in normalizedTags)
            {
                var existingTag = await _unitOfWork.Tags.FirstOrDefaultAsync(t => t.Name == tagName);

                Tag tag;
                if (existingTag != null)
                {
                    tag = existingTag;
                }
                else
                {
                    tag = new Tag { Name = tagName };
                    await _unitOfWork.Tags.AddAsync(tag);
                }

                var workoutTag = new WorkoutTag
                {
                    WorkoutId = workout.Id,
                    TagId = tag.Id
                };

                workout.WorkoutTags.Add(workoutTag);
            }
        }

        await _unitOfWork.Workouts.AddAsync(workout);

        UpdateStreak(user);
        _unitOfWork.Users.Update(user);

        await _unitOfWork.SaveChangesAsync();

        await _personalRecordService.CheckAndUpdateRecordAsync(userId, workout);
        await _achievementService.CheckAndUnlockAsync(userId);

        var result = _mapper.Map<WorkoutResponseDto>(workout);
        result.Username = user.Username;

        result.UserProfilePhotoUrl = user.ProfilePhotoUrl;
        result.IsLikedByCurrentUser = false;
        result.Route = DeserializeRoute(workout.RouteCoordinates);

        return result;
    }

    public async Task<WorkoutResponseDto> GetByIdAsync(string workoutId, string currentUserId)
    {
        var workout = await _unitOfWork.Workouts.GetWithDetailsAsync(workoutId);
        if (workout == null)
            throw new NotFoundException("Workout", workoutId);

        bool isOwnWorkout = currentUserId == workout.UserId;

        if (!isOwnWorkout)
        {
            var isBlocked = await _blockService.IsBlockedAsync(currentUserId, workout.UserId);
            if (isBlocked)
                throw new UnauthorizedActionException("Bu antrenmanı görüntüleyemezsiniz.");

            var owner = await _unitOfWork.Users.GetByIdAsync(workout.UserId);
            if (owner != null && owner.IsPrivate)
            {
                var isAcceptedFollower = await _unitOfWork.Follows.AnyAsync(f =>
                f.FollowerId == currentUserId && f.FollowingId == workout.UserId && f.IsAccepted);

                if (!isAcceptedFollower)
                    throw new UnauthorizedActionException("Bu antrenmanı görüntülemek için hesabı takip etmelisin.");
            }
        }

        var result = _mapper.Map<WorkoutResponseDto>(workout);
        result.IsLikedByCurrentUser = await _unitOfWork.Likes.HasLikedAsync(currentUserId, workoutId);
        result.Route = DeserializeRoute(workout.RouteCoordinates);

        return result;
    }



    public async Task<IEnumerable<WorkoutResponseDto>> GetFeedAsync(string userId, int page, int pageSize, string sortBy = "chronological")
    {
        var workouts = sortBy.Equals("engagement", StringComparison.OrdinalIgnoreCase)
        ? await _unitOfWork.Workouts.GetFeedForUserByEngagementAsync(userId, page, pageSize)
        : await _unitOfWork.Workouts.GetFeedForUserAsync(userId, page, pageSize);

        var results = new List<WorkoutResponseDto>();
        var workoutIds = workouts.Select(w => w.Id).ToList();
        var mySavedIds = (await _unitOfWork.SavedWorkouts.FindAsync(s => s.UserId == userId && workoutIds.Contains(s.WorkoutId)))
            .Select(s => s.WorkoutId).ToHashSet();
        foreach (var workout in workouts)
        {
            var dto = _mapper.Map<WorkoutResponseDto>(workout);
            dto.IsLikedByCurrentUser=await _unitOfWork.Likes.HasLikedAsync(userId,workout.Id);
            dto.IsSavedByCurrentUser = mySavedIds.Contains(workout.Id);
            results.Add(dto);
        }

        return results;
    }

    public async Task<IEnumerable<WorkoutResponseDto>> GetByUserIdAsync(string userId)
    {
        var workouts = await _unitOfWork.Workouts.GetByUserIdAsync(userId);

        var results = new List<WorkoutResponseDto>();
        foreach (var workout in workouts)
        {
            results.Add(_mapper.Map<WorkoutResponseDto>(workout));
        }

        return results;
    }

    public async Task<IEnumerable<WorkoutResponseDto>> GetByTagAsync(string tagName, string? requestingUserId)
    {
        var workouts = await _unitOfWork.Workouts.GetByTagNameAsync(tagName);
        var allFollows = requestingUserId == null
            ? new List<Follow>()
            : await _unitOfWork.Follows.FindAsync(f => f.FollowerId == requestingUserId && f.IsAccepted);

        var results = new List<WorkoutResponseDto>();
        foreach (var workout in workouts)
        {
            if (!await CanViewWorkoutAsync(workout, requestingUserId, allFollows))
                continue;

            results.Add(_mapper.Map<WorkoutResponseDto>(workout));
        }

        return results;
    }







    public async Task<IEnumerable<WorkoutResponseDto>> GetByTypeAsync(WorkoutType type, string? requestingUserId)
    {
        var workouts = await _unitOfWork.Workouts.GetByTypeAsync(type);
        var allFollows = requestingUserId == null
            ? new List<Follow>()
            : await _unitOfWork.Follows.FindAsync(f => f.FollowerId == requestingUserId && f.IsAccepted);

        var results = new List<WorkoutResponseDto>();
        foreach (var workout in workouts)
        {
            if (!await CanViewWorkoutAsync(workout, requestingUserId, allFollows))
                continue;

            results.Add(_mapper.Map<WorkoutResponseDto>(workout));
        }

        return results;
    }




    public async Task<WorkoutResponseDto> UpdateAsync(string workoutId, string userId, UpdateWorkoutDto dto)
    {
        var workout = await _unitOfWork.Workouts.GetWithDetailsAsync(workoutId);
        if (workout == null)
            throw new NotFoundException("Workout", workoutId);

        if (workout.UserId != userId)
            throw new UnauthorizedActionException("Bu antrenmanı düzenleme yetkiniz yok.");

        if (dto.Description != null)
            workout.Description = dto.Description;

        if (dto.Duration.HasValue)
            workout.Duration = dto.Duration;

        if (dto.Distance.HasValue)
            workout.Distance = dto.Distance;

        if (dto.WeightKg.HasValue)
            workout.WeightKg = dto.WeightKg;

        if (dto.Reps.HasValue)
            workout.Reps = dto.Reps;

        if (dto.Sets.HasValue)
            workout.Sets = dto.Sets;

        if (dto.DistanceMeters.HasValue)
            workout.DistanceMeters = dto.DistanceMeters;

        if (dto.FocusArea != null)
            workout.FocusArea = dto.FocusArea;

        if (dto.CustomStat != null)
            workout.CustomStat = dto.CustomStat;

        if (dto.RemovePhoto && !string.IsNullOrEmpty(workout.PhotoUrl))
        {
            _fileService.DeleteFile(workout.PhotoUrl);
            workout.PhotoUrl = null;
        }
        else if (dto.Photo != null)
        {
            if (!string.IsNullOrEmpty(workout.PhotoUrl))
                _fileService.DeleteFile(workout.PhotoUrl);

            workout.PhotoUrl = await _fileService.SaveFileAsync(dto.Photo, "workouts");
        }

        if (dto.RemoveVideo && !string.IsNullOrEmpty(workout.VideoUrl))
        {
            _fileService.DeleteFile(workout.VideoUrl);
            workout.VideoUrl = null;
        }
        else if (dto.Video != null)
        {
            if (dto.Video.Length > 50 * 1024 * 1024)
                throw new ValidationException("Video boyutu 50MB'ı geçemez.");

            var allowedVideoTypes = new[] { "video/mp4", "video/quicktime", "video/webm" };
            if (!allowedVideoTypes.Contains(dto.Video.ContentType))
                throw new ValidationException("Desteklenmeyen video formatı. mp4, mov veya webm kullanın.");

            if (!string.IsNullOrEmpty(workout.VideoUrl))
                _fileService.DeleteFile(workout.VideoUrl);

            workout.VideoUrl = await _fileService.SaveFileAsync(dto.Video, "workouts");
        }

        _unitOfWork.Workouts.Update(workout);
        await _unitOfWork.SaveChangesAsync();
        await _achievementService.CheckAndUnlockAsync(userId);

        var result = _mapper.Map<WorkoutResponseDto>(workout);
        result.IsLikedByCurrentUser = await _unitOfWork.Likes.HasLikedAsync(userId, workoutId);
        result.Route = DeserializeRoute(workout.RouteCoordinates);

        return result;
    }

    public async Task DeleteAsync

    (string workoutId, string userId)
    {
        var workout = await _unitOfWork.Workouts.GetByIdAsync(workoutId);
        if (workout == null)
            throw new NotFoundException("Workout", workoutId);

        if (workout.UserId != userId)
            throw new UnauthorizedActionException("Bu antrenmanı silme yetkiniz yok.");

        if (!string.IsNullOrEmpty(workout.PhotoUrl))
            _fileService.DeleteFile(workout.PhotoUrl);
        if (!string.IsNullOrEmpty(workout.VideoUrl))
            _fileService.DeleteFile(workout.VideoUrl);

        _unitOfWork.Workouts.Delete(workout);
        await _unitOfWork.SaveChangesAsync();
    }
    private async Task<bool> CanViewWorkoutAsync(Workout workout, string? requestingUserId, IEnumerable<Follow> allFollows)
    {
        if (requestingUserId != null && workout.UserId == requestingUserId)
            return true;

        if (requestingUserId != null)
        {
            var isBlocked = await _blockService.IsBlockedAsync(requestingUserId, workout.UserId);
            if (isBlocked)
                return false;
        }

        if (workout.User != null && workout.User.IsPrivate)
        {
            var isAcceptedFollower = requestingUserId != null &&
            allFollows.Any(f => f.FollowerId == requestingUserId && f.FollowingId == workout.UserId && f.IsAccepted);

            if (!isAcceptedFollower)
                return false;
        }

        return true;
    }



    private static List<CoordinateDto>? DeserializeRoute(string? routeJson)
    {
        if (string.IsNullOrEmpty(routeJson))
            return null;

        return System.Text.Json.JsonSerializer.Deserialize<List<CoordinateDto>>(routeJson);
    }

    private void UpdateStreak(User user)
    {
        var today = DateTime.UtcNow.Date;

        if (user.LastWorkoutDate == null)
        {
            user.CurrentStreak = 1;
        }
        else
        {
            var daysSinceLastWorkout = (today - user.LastWorkoutDate.Value.Date).Days;

            if (daysSinceLastWorkout == 1)
            {
                user.CurrentStreak++;
            }
            else if (daysSinceLastWorkout > 1)
            {
                user.CurrentStreak = 1;
            }
        }

        if (user.CurrentStreak > user.LongestStreak)
            user.LongestStreak = user.CurrentStreak;

        user.LastWorkoutDate = today;
    }

    public async Task<IEnumerable<WorkoutResponseDto>> GetByUserIdPublicAsync(string userId, string? requestingUserId)
    {
        var targetUser = await _unitOfWork.Users.GetByIdAsync(userId);
        if (targetUser == null)
            throw new NotFoundException("User", userId);

        bool isOwnProfile = requestingUserId == userId;
        if (!isOwnProfile && requestingUserId != null && await _blockService.IsBlockedAsync(requestingUserId, userId))
            return Enumerable.Empty<WorkoutResponseDto>();

        if (targetUser.IsPrivate && !isOwnProfile)
        {
            var isAcceptedFollower = requestingUserId != null &&
            await _unitOfWork.Follows.AnyAsync(f => f.FollowerId == requestingUserId && f.FollowingId == userId && f.IsAccepted);

            if (!isAcceptedFollower)
                return Enumerable.Empty<WorkoutResponseDto>();
        }

        var workouts = await _unitOfWork.Workouts.GetByUserIdAsync(userId);

        var results = new List<WorkoutResponseDto>();
        foreach (var workout in workouts)
        {
            results.Add(_mapper.Map<WorkoutResponseDto>(workout));
        }

        return results;
    }





}
