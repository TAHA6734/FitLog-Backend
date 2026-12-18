using FitLog.Application.DTOs.Story;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Exceptions;
using FitLog.Domain.Interfaces;

namespace FitLog.Application.Services;

public class StoryService : IStoryService
{
    private static readonly int[] AllowedDurations = { 5, 10, 15 };
    private static readonly string[] AllowedFontFamilies = { "sans", "serif", "mono", "impact" };

    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileService _fileService;
    private readonly IBlockService _blockService;

    public StoryService(IUnitOfWork unitOfWork, IFileService fileService, IBlockService blockService)
    {
        _unitOfWork = unitOfWork;
        _fileService = fileService;
        _blockService = blockService;
    }
    private static double ClampMusicStart(double? value)
    {
        if (value == null || double.IsNaN(value.Value) || double.IsInfinity(value.Value))
            return 0;

        return Math.Clamp(value.Value, 0, 3600); // en fazla 1 saatlik bir şarkı varsayımı
    }



    public async Task<StoryResponseDto> CreateAsync(string userId, CreateStoryDto dto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User", userId);

        if (dto.Media == null)
            throw new ValidationException("Bir fotoğraf veya video seçmelisin.");

        var isVideo = dto.Media.ContentType.StartsWith("video/");

        if (isVideo)
        {
            if (dto.Media.Length > 50 * 1024 * 1024)
                throw new ValidationException("Video boyutu 50MB'ı geçemez.");

            var allowedVideoTypes = new[] { "video/mp4", "video/quicktime", "video/webm" };
            if (!allowedVideoTypes.Contains(dto.Media.ContentType))
                throw new ValidationException("Desteklenmeyen video formatı. mp4, mov veya webm kullanın.");
        }
        else
        {
            if (!dto.Media.ContentType.StartsWith("image/"))
                throw new ValidationException("Hikaye için sadece fotoğraf veya video yüklenebilir.");
            if (dto.Media.Length > 10 * 1024 * 1024)
                throw new ValidationException("Fotoğraf boyutu 10MB'ı geçemez.");
        }

        if (dto.TextContent != null && dto.TextContent.Length > 300)
            throw new ValidationException("Hikaye metni en fazla 300 karakter olabilir.");
        if (dto.TextColor != null && dto.TextColor.Length > 30)
            throw new ValidationException("Geçersiz metin rengi.");

        var mediaUrl = await _fileService.SaveFileAsync(dto.Media, "stories");

        string? musicUrl = null;
        if (dto.Music != null)
        {
            if (!dto.Music.ContentType.StartsWith("audio/"))
                throw new ValidationException("Müzik dosyası ses formatında olmalı.");

            if (dto.Music.Length > 15 * 1024 * 1024)
                throw new ValidationException("Müzik dosyası boyutu 15MB'ı geçemez.");

            musicUrl = await _fileService.SaveFileAsync(dto.Music, "story-music");
        }

        var duration = dto.DurationSeconds.HasValue && AllowedDurations.Contains(dto.DurationSeconds.Value)
        ? dto.DurationSeconds.Value
        : 5;

        string? fontFamily = null;
        if (!string.IsNullOrEmpty(dto.TextContent))
        {
            fontFamily = !string.IsNullOrEmpty(dto.TextFontFamily) && AllowedFontFamilies.Contains(dto.TextFontFamily)
            ? dto.TextFontFamily
            : "sans";
        }

        var story = new Story
        {
            UserId = userId,
            MediaUrl = mediaUrl,
            MediaType = isVideo ? "video" : "image",
            DurationSeconds = duration,
            TextContent = string.IsNullOrWhiteSpace(dto.TextContent) ? null : dto.TextContent.Trim(),
            TextFontFamily = fontFamily,
            TextFontSize = dto.TextFontSize.HasValue ? Math.Clamp(dto.TextFontSize.Value, 8, 120) : null,
            TextColor = dto.TextColor,
            TextPositionXPercent = dto.TextPositionXPercent.HasValue ? Math.Clamp(dto.TextPositionXPercent.Value, 0, 100) : null,
            TextPositionYPercent = dto.TextPositionYPercent.HasValue ? Math.Clamp(dto.TextPositionYPercent.Value, 0, 100) : null,
            MusicUrl = musicUrl,
            MusicStartSeconds = musicUrl != null ? ClampMusicStart(dto.MusicStartSeconds) : null

        };

        await _unitOfWork.Stories.AddAsync(story);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(story, isViewed: true, viewCount: 0);
    }

    public async Task<IEnumerable<StoryFeedGroupDto>> GetFeedStoriesAsync(string userId)
    {
        var now = DateTime.UtcNow;
        var followingIdList = (await _unitOfWork.Follows.GetFollowingIdsAsync(userId)).ToList();
        var followingIds = followingIdList.ToHashSet();
        var activeStories = await _unitOfWork.Stories.FindAsync(s =>
            s.ExpiresAt > now && (s.UserId == userId || followingIdList.Contains(s.UserId)));
        var activeStoryIds = activeStories.Select(s => s.Id).ToList();
        var allViews = await _unitOfWork.StoryViews.FindAsync(v => activeStoryIds.Contains(v.StoryId));
        var myViewedStoryIds = allViews.Where(v => v.ViewerId == userId).Select(v => v.StoryId).ToHashSet();

        var relevantStories = new List<Story>();
        foreach (var story in activeStories)
        {
            bool isOwn = story.UserId == userId;
            bool isFollowedAuthor = followingIds.Contains(story.UserId);
            if (!isOwn && !isFollowedAuthor)
                continue;

            if (!isOwn)
            {
                var isBlocked = await _blockService.IsBlockedAsync(userId, story.UserId);
                if (isBlocked)
                    continue;
            }

            relevantStories.Add(story);
        }

        var result = new List<StoryFeedGroupDto>();

        foreach (var group in relevantStories.GroupBy(s => s.UserId))
        {
            var author = await _unitOfWork.Users.GetByIdAsync(group.Key);
            if (author == null)
                continue;

            var storyDtos = new List<StoryResponseDto>();
            bool hasUnseen = false;

            foreach (var s in group.OrderBy(s => s.CreatedAt))
            {
                var isViewed = myViewedStoryIds.Contains(s.Id);
                if (!isViewed && s.UserId != userId)
                    hasUnseen = true;

                int viewCount = s.UserId == userId
                ? allViews.Count(v => v.StoryId == s.Id)
                : 0;

                storyDtos.Add(MapToDto(s, isViewed, viewCount));
            }

            result.Add(new StoryFeedGroupDto
            {
                UserId = author.Id,
                Username = author.Username,
                ProfilePhotoUrl = author.ProfilePhotoUrl,
                IsOwn = author.Id == userId,
                HasUnseenStory = hasUnseen,
                Stories = storyDtos
            });
        }

        return result
        .OrderByDescending(g => g.IsOwn)
        .ThenByDescending(g => g.HasUnseenStory)
        .ThenByDescending(g => g.Stories.Max(s => s.CreatedAt))
        .ToList();
    }

    public async Task MarkViewedAsync(string storyId, string viewerId)
    {
        var story = await _unitOfWork.Stories.GetByIdAsync(storyId);
        if (story == null)
            throw new NotFoundException("Story", storyId);

        if (story.UserId == viewerId)
            return;

        // Sadece hikayeyi görebilen (kabul edilmiş takipçi, engellenmemiş) kullanıcılar görüntülenme bırakabilir
        var canView = await _unitOfWork.Follows.AnyAsync(f => f.FollowerId == viewerId && f.FollowingId == story.UserId && f.IsAccepted)
                      && !await _blockService.IsBlockedAsync(viewerId, story.UserId);
        if (!canView)
            throw new UnauthorizedActionException("Bu hikayeyi görüntüleyemezsin.");

        var alreadyViewed = await _unitOfWork.StoryViews.AnyAsync(v => v.StoryId == storyId && v.ViewerId == viewerId);
        if (alreadyViewed)
            return;

        var view = new StoryView { StoryId = storyId, ViewerId = viewerId };
        await _unitOfWork.StoryViews.AddAsync(view);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<StoryViewerDto>> GetViewersAsync(string storyId, string ownerId)
    {
        var story = await _unitOfWork.Stories.GetByIdAsync(storyId);
        if (story == null)
            throw new NotFoundException("Story", storyId);

        if (story.UserId != ownerId)
            throw new UnauthorizedActionException("Bu hikayenin görüntüleyenlerini göremezsin.");

        var viewsForStory = (await _unitOfWork.StoryViews.FindAsync(v => v.StoryId == storyId)).OrderByDescending(v => v.ViewedAt);

        var result = new List<StoryViewerDto>();
        foreach (var v in viewsForStory)
        {
            var viewer = await _unitOfWork.Users.GetByIdAsync(v.ViewerId);
            if (viewer == null)
                continue;

            result.Add(new StoryViewerDto
            {
                UserId = viewer.Id,
                Username = viewer.Username,
                ProfilePhotoUrl = viewer.ProfilePhotoUrl,
                ViewedAt = v.ViewedAt
            });
        }

        return result;
    }

    public async Task DeleteAsync(string storyId, string userId)
    {
        var story = await _unitOfWork.Stories.GetByIdAsync(storyId);
        if (story == null)
            throw new NotFoundException("Story", storyId);

        if (story.UserId != userId)
            throw new UnauthorizedActionException("Bu hikayeyi silme yetkin yok.");

        if (!string.IsNullOrEmpty(story.MediaUrl))
            _fileService.DeleteFile(story.MediaUrl);
        if (!string.IsNullOrEmpty(story.MusicUrl))
            _fileService.DeleteFile(story.MusicUrl);

        _unitOfWork.Stories.Delete(story);
        await _unitOfWork.SaveChangesAsync();
    }

    private static StoryResponseDto MapToDto(Story s, bool isViewed, int viewCount)
    {
        return new StoryResponseDto
        {
            Id = s.Id,
            UserId = s.UserId,
            MediaUrl = s.MediaUrl,
            MediaType = s.MediaType,
            DurationSeconds = s.DurationSeconds,
            TextContent = s.TextContent,
            TextFontFamily = s.TextFontFamily,
            TextFontSize = s.TextFontSize,
            TextColor = s.TextColor,
            TextPositionXPercent = s.TextPositionXPercent,
            TextPositionYPercent = s.TextPositionYPercent,
            MusicUrl = s.MusicUrl,
            MusicStartSeconds = s.MusicStartSeconds,
            CreatedAt = s.CreatedAt,
            ExpiresAt = s.ExpiresAt,
            IsViewedByCurrentUser = isViewed,
            ViewCount = viewCount
        };
    }
}

