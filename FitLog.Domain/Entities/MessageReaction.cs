using Visus.Cuid;
namespace FitLog.Domain.Entities;

public class MessageReaction
{
    public string Id { get; set; } = new Cuid2().ToString();
    public string MessageId { get; set; }=string.Empty;
    public Message Message { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
    public User User { get; set; }=null!;

    public  string Emoji { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
