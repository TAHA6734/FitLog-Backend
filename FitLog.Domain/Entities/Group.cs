using Visus.Cuid;

namespace FitLog.Domain.Entities;

public class Group
{
    public string Id { get; set; } = new Cuid2().ToString();    
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? PhotoUrl { get; set; }


    public string CreatedByUserId { get; set; } = string.Empty;
    public User CreatedBy { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<GroupMember> Members { get; set; } = new List<GroupMember>();
}
