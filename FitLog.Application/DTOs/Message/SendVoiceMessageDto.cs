using Microsoft.AspNetCore.Http;

namespace FitLog.Application.DTOs.Message;

public class SendVoiceMessageDto
{
    public IFormFile Voice { get; set; } = null!;
    public string? ReplyToMessageId { get; set; }
}
