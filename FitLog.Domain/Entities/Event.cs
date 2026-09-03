using Visus.Cuid;

namespace FitLog.Domain.Entities;

public class Event
{
    public string Id { get; set; } = new Cuid2().ToString();

    public string GroupId { get; set; } = string.Empty;
    public Group Group { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Location { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public DateTime EventDate { get; set; }

    public string CreatedByUserId { get; set; } = string.Empty;
    public User CreatedBy { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<EventParticipant> Participants { get; set; } = new List<EventParticipant>();
}
