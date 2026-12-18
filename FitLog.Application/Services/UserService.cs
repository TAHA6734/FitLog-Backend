using AutoMapper;
using FitLog.Application.DTOs.User;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Enums;
using FitLog.Domain.Exceptions;
using FitLog.Domain.Interfaces;
using Org.BouncyCastle.Asn1.Ocsp;
using System.ComponentModel;

namespace FitLog.Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IFileService _fileService;
    private readonly IBlockService _blockService;

    public UserService(IUnitOfWork unitOfWork, IMapper mapper, IFileService fileService, IBlockService blockService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _fileService = fileService;
        _blockService = blockService;
    }


    public async Task CompleteOnboardingAsync(string userId, CompleteOnboardingDto dto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId );
        if (user == null)
            throw new NotFoundException("User", userId);


        user.PreferredWorkoutTypes = string.Join(",", dto.PreferredWorkoutTypes.Select(t => (int)t));
        user.FitnessGoal = dto.FitnessGoal;
        user.City = dto.City;
        user.HasCompletedOnboarding = true;

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<UserProfileDto> GetProfileAsync(string userId, string? requestingUserId = null)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User", userId);


        bool isOwnProfileCheck = requestingUserId == userId;
        if (!isOwnProfileCheck && requestingUserId != null)
        {
            var isBlocked = await _blockService.IsBlockedAsync(requestingUserId, userId);
            if (isBlocked)
                throw new UnauthorizedActionException("Bu profili görüntüleyemezsiniz.");
        }

        await EnsurePremiumStatusAsync(user);

        var dto = _mapper.Map<UserProfileDto>(user);
        dto.StatsVisibility = user.StatsVisibility.ToString();

        dto.FollowerCount = await _unitOfWork.Follows.CountAsync(f => f.FollowingId == userId && f.IsAccepted);
        dto.FollowingCount = await _unitOfWork.Follows.CountAsync(f => f.FollowerId == userId && f.IsAccepted);

        var userWorkouts = await _unitOfWork.Workouts.GetByUserIdAsync(userId);
        dto.TotalWorkouts = userWorkouts.Count();


        bool isOwnProfile = requestingUserId == userId;

        bool isAcceptedFollower = false;
        if (requestingUserId != null && !isOwnProfile)
        {
            var follow = await _unitOfWork.Follows.FirstOrDefaultAsync(f => f.FollowerId == requestingUserId && f.FollowingId == userId);

            dto.FollowStatus = follow == null ? "none" : (follow.IsAccepted ? "accepted" : "pending");
            isAcceptedFollower = follow?.IsAccepted == true;
        }
        else if (isOwnProfile)
        {
            dto.FollowStatus = "self";
        }


        if (user.IsPrivate && !isOwnProfile && !isAcceptedFollower)
        {
            dto.Bio = null;
        }

        if (isOwnProfile)
        {
            dto.CanViewStats = true;
        }
        else if (user.StatsVisibility == Domain.Enums.StatsVisibility.Public)
        {
            dto.CanViewStats = true;
        }
        else if (user.StatsVisibility == Domain.Enums.StatsVisibility.FollowersOnly)
        {
            dto.CanViewStats = isAcceptedFollower;
        }
        else
        {
            dto.CanViewStats = false;
        }

        return dto;
    }



    public async Task<IEnumerable<LeaderboardEntryDto>> GetStreakLeaderboardAsync()
    {
        var allUsers = await _unitOfWork.Users.GetAllAsync();
        var eligibleUsers = allUsers.Where(u=>u.ShowOnLeaderboard && u.CurrentStreak > 0);

        var ranked = eligibleUsers
            .OrderByDescending(u=>u.CurrentStreak)
            .Select((u,Index)=> new LeaderboardEntryDto
            {
                Rank = Index+1,
                UserId = u.Id,
                Username = u.Username,
                ProfilePhotoUrl = u.ProfilePhotoUrl,
                Value = u.CurrentStreak
            })
            .Take(50) .ToList();

        return ranked;
    }

    public async Task<IEnumerable<LeaderboardEntryDto>> GetWeeklyDistanceLeaderboardAsync()
    {
        var cutoffDate = DateTime.UtcNow.Date.AddDays(-6); // son 7 gün (bugün dahil), takvim haftasına bağlı değil

        var allUsers = await _unitOfWork.Users.GetAllAsync();
        var eligibleUsers = allUsers.Where(u => u.ShowOnLeaderboard);

        var results = new List<LeaderboardEntryDto>();

        foreach (var user in eligibleUsers)
        {
            var workouts = await _unitOfWork.Workouts.GetByUserIdAsync(user.Id);
            var weeklyDistance = workouts
            .Where(w => w.CreatedAt.Date >= cutoffDate)
            .Sum(w => w.Distance ?? 0);

            if (weeklyDistance > 0)
            {
                results.Add(new LeaderboardEntryDto
                {
                    UserId = user.Id,
                    Username = user.Username,
                    ProfilePhotoUrl = user.ProfilePhotoUrl,
                    Value = weeklyDistance
                });
            }
        }
        var ranked = results.OrderByDescending(r => r.Value).ToList();
        for (int i = 0; i < ranked.Count; i++)
            ranked[i].Rank = i + 1;

        return ranked.Take(50);
    }
    public async Task<IEnumerable<DevelopmentScoreEntryDto>> GetWeeklyDevelopmentScoreLeaderboardAsync()
    {
        var today = DateTime.UtcNow.Date;
        var thisWeekStart = today.AddDays(-6);
        var lastWeekStart = today.AddDays(-13);
        var lastWeekEnd = today.AddDays(-7);

        var allUsers = await _unitOfWork.Users.GetAllAsync();
        var eligibleUsers = allUsers.Where(u => u.ShowOnLeaderboard).ToList();

        var inputs = new List<DevelopmentScoreCalculator.CriteriaInput>();
        var rawDataByUserId = new Dictionary<string, (double distance, int activeDays, double paceImprovement, double elevation, int variety)>();

        foreach (var user in eligibleUsers)
        {
            var workouts = await _unitOfWork.Workouts.GetByUserIdAsync(user.Id);

            var thisWeekWorkouts = workouts
                .Where(w => w.CreatedAt.Date >= thisWeekStart && w.CreatedAt.Date <= today)
                .ToList();

            if (!thisWeekWorkouts.Any())
                continue;

            var lastWeekWorkouts = workouts
                .Where(w => w.CreatedAt.Date >= lastWeekStart && w.CreatedAt.Date <= lastWeekEnd)
                .ToList();

            double totalDistance = thisWeekWorkouts.Sum(w => w.Distance ?? 0);
            int activeDays = thisWeekWorkouts.Select(w => w.CreatedAt.Date).Distinct().Count();
            double elevation = thisWeekWorkouts.Sum(w => w.ElevationGainMeters ?? 0);
            int variety = thisWeekWorkouts.Select(w => w.Type).Distinct().Count();
            double paceImprovement = CalculatePaceImprovement(thisWeekWorkouts, lastWeekWorkouts);

            inputs.Add(new DevelopmentScoreCalculator.CriteriaInput
            {
                UserId = user.Id,
                TotalDistanceKm = totalDistance,
                ActiveDayCount = activeDays,
                PaceImprovement = paceImprovement,
                ElevationGainMeters = elevation,
                SportVarietyCount = variety
            });

            rawDataByUserId[user.Id] = (totalDistance, activeDays, paceImprovement, elevation, variety);
        }

        var scores = DevelopmentScoreCalculator.Calculate(inputs);
        var rankedScores = scores.OrderByDescending(s => s.ClosenessCoefficient).ToList();

        var result = new List<DevelopmentScoreEntryDto>();
        for (int i = 0; i < rankedScores.Count; i++)
        {
            var user = eligibleUsers.First(u => u.Id == rankedScores[i].UserId);
            var raw = rawDataByUserId[rankedScores[i].UserId];

            result.Add(new DevelopmentScoreEntryDto
            {
                Rank = i + 1,
                UserId = user.Id,
                Username = user.Username,
                ProfilePhotoUrl = user.ProfilePhotoUrl,
                Score = rankedScores[i].ClosenessCoefficient,
                TotalDistanceKm = raw.distance,
                ActiveDayCount = raw.activeDays,
                PaceImprovement = raw.paceImprovement,
                ElevationGainMeters = raw.elevation,
                SportVarietyCount = raw.variety
            });
        }

        return result.Take(50);
    }

    private static double CalculatePaceImprovement(List<Workout> thisWeek, List<Workout> lastWeek)
    {
        var thisWeekPace = AveragePaceMinutesPerKm(thisWeek);
        var lastWeekPace = AveragePaceMinutesPerKm(lastWeek);

        if (thisWeekPace == null || lastWeekPace == null)
            return 0;

        return Math.Round(lastWeekPace.Value - thisWeekPace.Value, 2);
    }

    private static double? AveragePaceMinutesPerKm(List<Workout> workouts)
    {
        var eligible = workouts
            .Where(w => (w.Type == WorkoutType.Running || w.Type == WorkoutType.Cycling)
                        && w.Distance.HasValue && w.Distance.Value > 0
                        && w.Duration.HasValue)
            .ToList();

        if (!eligible.Any())
            return null;

        var paces = eligible.Select(w => w.Duration!.Value.TotalMinutes / w.Distance!.Value);
        return paces.Average();
    }

    public async Task<WeeklySummaryDto> GetWeeklySummaryAsync(string userId)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if(user == null)
        {
            throw new NotFoundException("User",userId);
        }
        var today = DateTime.UtcNow.Date;
        var weekStart = today.AddDays(-(int)today.DayOfWeek + (int)DayOfWeek.Monday);
        if (today.DayOfWeek == DayOfWeek.Sunday)
            weekStart = weekStart.AddDays(-7);


        var weekEnd = weekStart.AddDays(7);

        var allWorkouts = await _unitOfWork.Workouts.GetByUserIdAsync(userId);
        var weeklyWorkouts = allWorkouts
            .Where(w=>w.CreatedAt.Date >= weekStart && w.CreatedAt.Date < weekEnd)
            .ToList();


        return new WeeklySummaryDto
        {
            TotalWorkouts = weeklyWorkouts.Count,
            TotalDistance = weeklyWorkouts.Sum(w => w.Distance ?? 0),
            TotalDuration = TimeSpan.FromTicks(weeklyWorkouts.Sum(w => (w.Duration ?? TimeSpan.Zero).Ticks)),
            CurrentStreak = user.CurrentStreak,
            WeekStart = weekStart,
            WeekEnd = weekEnd.AddDays(-1)
        };
    }

    public async Task<IEnumerable<WorkoutPartnerDto>> GetWorkoutPartnerSuggestionsAsync(string userId)
    {
        var currentUser = await _unitOfWork.Users.GetByIdAsync(userId);
        if (currentUser == null)
            throw new NotFoundException("User", userId);

        var myTypes = ParsePreferredTypes(currentUser.PreferredWorkoutTypes);

        if (string.IsNullOrWhiteSpace(currentUser.City) || !myTypes.Any())
            return Enumerable.Empty<WorkoutPartnerDto>();

        var city = currentUser.City;
        // Bekleyen istekler dahil: zaten takip edilen / istek gönderilen kişiler önerilmez
        var followingIds = (await _unitOfWork.Follows.FindAsync(f => f.FollowerId == userId))
            .Select(f => f.FollowingId).ToHashSet();
        var blockedIds = (await _unitOfWork.BlockedUsers.FindAsync(b => b.BlockerId == userId || b.BlockedId == userId))
            .Select(b => b.BlockerId == userId ? b.BlockedId : b.BlockerId).ToHashSet();
        var sameCityUsers = await _unitOfWork.Users.FindAsync(u => u.Id != userId && u.City == city);
        var candidates = sameCityUsers.Where(u => !followingIds.Contains(u.Id) && !blockedIds.Contains(u.Id));

        var results = new List<WorkoutPartnerDto>();

        foreach (var candidate in candidates)
        {
            var theirTypes = ParsePreferredTypes(candidate.PreferredWorkoutTypes);
            var matchScore = myTypes.Intersect(theirTypes).Count();

            if (matchScore > 0)
            {
                results.Add(new WorkoutPartnerDto
                {
                    UserId = candidate.Id,
                    Username = candidate.Username,
                    ProfilePhotoUrl = candidate.ProfilePhotoUrl,
                    City = candidate.City,
                    MatchScore = matchScore
                });
            }
        }

        return results.OrderByDescending(r => r.MatchScore).Take(20);
    }

    private static List<int> ParsePreferredTypes(string? typesString)
    {
        if (string.IsNullOrEmpty(typesString))
            return new List<int>();

        return typesString.Split(',', StringSplitOptions.RemoveEmptyEntries)
        .Select(t => int.TryParse(t, out var v) ? v : -1)
        .Where(v => v >= 0)
        .ToList();
    }
    private async Task EnsurePremiumStatusAsync(User user)
    {
        if (user.IsPremium && user.PremiumExpiresAt.HasValue && user.PremiumExpiresAt.Value < DateTime.UtcNow)
        {
            user.IsPremium = false;
            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveChangesAsync();
        }
    }



    public async Task<bool> HasCompletedOnboardingAsync(string userId)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User", userId);

        return user.HasCompletedOnboarding;
    }

    public async Task<IEnumerable<UserProfileDto>> SearchUsersAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return Enumerable.Empty<UserProfileDto>();

        var term = query.Trim();
        var filtered = (await _unitOfWork.Users.FindAsync(u => u.Username.Contains(term)))
            .OrderBy(u => u.Username.Length)
            .Take(30)
            .ToList();
        var results = _mapper.Map<List<UserProfileDto>>(filtered);
        for (int i = 0; i < filtered.Count; i++)
        {
            var id = filtered[i].Id;
            results[i].FollowerCount = await _unitOfWork.Follows.CountAsync(f => f.FollowingId == id && f.IsAccepted);
            results[i].FollowingCount = await _unitOfWork.Follows.CountAsync(f => f.FollowerId == id && f.IsAccepted);
            // Gizli hesapların biyografisi aramada da gizli kalsın
            if (filtered[i].IsPrivate)
                results[i].Bio = null;
        }
        return results;
    }

    public async Task UpdateLeaderboardVisibilityAsync(string userId, bool showOnLeaderboard)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null) 
            throw new NotFoundException("User",userId);

        user.ShowOnLeaderboard = showOnLeaderboard;
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UpdatePrivacyAsync(string userId, bool isPrivate)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User", userId);

        user.IsPrivate = isPrivate;
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();   
    }

    public async Task<UserProfileDto> UpdateProfileAsync(string userId, UpdateProfileDto dto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
        {
            throw new NotFoundException("User", userId);
        }

        if (dto.Bio != null)
        {
            user.Bio = dto.Bio.Trim();
        }

        if (dto.City != null)
        {
            user.City = dto.City;
        }

        if (dto.ProfilePhoto != null && !dto.ProfilePhoto.ContentType.StartsWith("image/"))
            throw new ValidationException("Profil fotoğrafı bir görsel olmalı.");
        if (dto.CoverPhoto != null && !dto.CoverPhoto.ContentType.StartsWith("image/"))
            throw new ValidationException("Kapak fotoğrafı bir görsel olmalı.");
        if ((dto.ProfilePhoto?.Length ?? 0) > 10 * 1024 * 1024 || (dto.CoverPhoto?.Length ?? 0) > 10 * 1024 * 1024)
            throw new ValidationException("Fotoğraf boyutu 10MB'ı geçemez.");

        if (dto.ProfilePhoto != null)
        {
            if (!string.IsNullOrEmpty(user.ProfilePhotoUrl))
                _fileService.DeleteFile(user.ProfilePhotoUrl);

            user.ProfilePhotoUrl = await _fileService.SaveFileAsync(dto.ProfilePhoto, "profiles");
        }

        if (dto.CoverPhoto != null)
        {
            if (!string.IsNullOrEmpty(user.CoverPhotoUrl))
                _fileService.DeleteFile(user.CoverPhotoUrl);

            user.CoverPhotoUrl = await _fileService.SaveFileAsync(dto.CoverPhoto, "covers");
        }

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<UserProfileDto>(user);
    }



    public async Task UpdateStatsVisibilityAsync(string userId, string visibility)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User", userId);

        if (!Enum.TryParse<StatsVisibility>(visibility, true, out var parsedVisibility))
            throw new ValidationException("Geçersiz görünürlük değeri.");


        user.StatsVisibility= parsedVisibility;
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();
    }
    private static readonly HashSet<string> ValidCoverThemes = new()
{
"sunset", "ocean", "royal", "emerald-gold", "midnight"
};

    public async Task SetPremiumAsync(string userId, bool isPremium)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User", userId);

        user.IsPremium = isPremium;
        user.PremiumSince = isPremium ? (user.PremiumSince ?? DateTime.UtcNow) : null;
        user.PremiumExpiresAt = null; // manuel/test anahtarı süresiz sayılır

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();
    }





    public async Task SetCoverThemeAsync(string userId, string theme)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User", userId);
        await EnsurePremiumStatusAsync(user);
        if (!user.IsPremium)
            throw new UnauthorizedActionException("Bu özellik sadece Premium üyeler için geçerlidir.");

        if (!ValidCoverThemes.Contains(theme))
            throw new ValidationException("Geçersiz kapak teması.");

        // Önceki kapak fotoğrafı Cloudinary'de kalmasın
        if (!string.IsNullOrEmpty(user.CoverPhotoUrl) && !user.CoverPhotoUrl.StartsWith("gradient:"))
            _fileService.DeleteFile(user.CoverPhotoUrl);

        user.CoverPhotoUrl = $"gradient:{theme}";
        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();
    }






}
