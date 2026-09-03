using Visus.Cuid;

namespace FitLog.Domain.Entities;

public class MessageDeletion
{
    public string Id { get; set; } = new Cuid2().ToString();
    public string MessageId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
}
