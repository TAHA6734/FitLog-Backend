using Visus.Cuid;

namespace FitLog.Domain.Entities;

public class Conversation
{
    public string Id { get; set; } = new Cuid2().ToString();
    public string UserOneId { get; set; } = string.Empty;
    public User UserOne { get; set; } = null!;
    public string UserTwoId { get; set; } = string.Empty;
    public User UserTwo { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastMessageAt { get; set; }
    public bool IsAccepted { get; set; } = true;
    public string? InitiatorId { get; set; }
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}


