using Visus.Cuid;

namespace FitLog.Domain.Entities;

public class EventParticipant
{
    public string Id { get; set; } = new Cuid2().ToString();

    public string EventId { get; set; } = string.Empty;
    public Event Event { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public User User { get; set; } = null!;

    public EventParticipationStatus Status { get; set; }
    public DateTime RespondedAt { get; set; } = DateTime.UtcNow;
}

public enum EventParticipationStatus
{
    Going,
    NotGoing
}





