using Visus.Cuid;

namespace FitLog.Domain.Entities;

public class CommentLike
{
    public string Id { get; set; } = new Cuid2().ToString();
    public string CommentId { get; set; } = string.Empty;
    public Comment Comment { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
    public User User { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

}
