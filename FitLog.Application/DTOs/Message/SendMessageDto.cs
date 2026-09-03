

using Microsoft.AspNetCore.Http;

namespace FitLog.Application.DTOs.Message;

public class SendMessageDto
{
    public string? Content {  get; set; }
    public IFormFile? Media {  get; set; }
    public string? ReplyToMessageId { get; set; }
}
