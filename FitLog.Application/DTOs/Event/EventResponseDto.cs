namespace FitLog.Application.DTOs.Event;

public class EventResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string GroupId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Location { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public DateTime EventDate { get; set; }
    public string CreatedByUserId { get; set; } = string.Empty;
    public string CreatedByUsername { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public int GoingCount { get; set; }
    public int NotGoingCount { get; set; }

    // İstek atan kullanıcının kendi oyu (henüz oy vermediyse null)
    public string? MyStatus { get; set; }

    public List<EventParticipantDto> Participants { get; set; } = new();
}

