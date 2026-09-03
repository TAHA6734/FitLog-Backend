using Microsoft.AspNetCore.Http;

namespace FitLog.Application.DTOs.Story;

public class CreateStoryDto
{
    public IFormFile Media { get; set; } = null!;
    public int? DurationSeconds { get; set; }

    public string? TextContent { get; set; }
    public string? TextFontFamily { get; set; }
    public int? TextFontSize { get; set; }
    public string? TextColor { get; set; }
    public double? TextPositionXPercent { get; set; }
    public double? TextPositionYPercent { get; set; }

    public IFormFile? Music { get; set; }
    public double? MusicStartSeconds { get; set; }
}

public class StoryResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string MediaUrl { get; set; } = string.Empty;
    public string MediaType { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }

    public string? TextContent { get; set; }
    public string? TextFontFamily { get; set; }
    public int? TextFontSize { get; set; }
    public string? TextColor { get; set; }
    public double? TextPositionXPercent { get; set; }
    public double? TextPositionYPercent { get; set; }

    public string? MusicUrl { get; set; }
    public double? MusicStartSeconds { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsViewedByCurrentUser { get; set; }
    public int ViewCount { get; set; }
}

public class StoryFeedGroupDto
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? ProfilePhotoUrl { get; set; }
    public bool IsOwn { get; set; }
    public bool HasUnseenStory { get; set; }
    public List<StoryResponseDto> Stories { get; set; } = new();
}

public class StoryViewerDto
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? ProfilePhotoUrl { get; set; }
    public DateTime ViewedAt { get; set; }
}









