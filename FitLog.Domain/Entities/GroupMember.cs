using Org.BouncyCastle.Tls;
using Visus.Cuid;
namespace FitLog.Domain.Entities;

public class GroupMember
{
    public string Id { get; set; } = new Cuid2().ToString();
    public string GroupId { get; set; } = string.Empty;
    public Group Group { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public User User { get; set; } = null!;

    public GroupRole Role { get; set; } = GroupRole.Member;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
public enum GroupRole
{
    Member,
    Admin
}
