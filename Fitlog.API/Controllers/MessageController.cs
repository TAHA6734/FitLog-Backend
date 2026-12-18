

using FitLog.Application.DTOs.Message;
using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;


namespace FitLog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MessageController : ControllerBase
{
    private readonly IMessageService _messageService;
    private readonly IHubContext<FitLog.API.Hubs.ChatHub> _hubContext;

    public MessageController(IMessageService messageService, IHubContext<FitLog.API.Hubs.ChatHub> hubContext)
    {
        _messageService = messageService;
        _hubContext = hubContext;
    }


    private string CurrentUserId =>
    User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpPost("send/{receiverId}")]
    public async Task<IActionResult> Send(string receiverId, [FromForm] SendMessageDto dto)
    {
        var result = await _messageService.SendMessageAsync(CurrentUserId, receiverId, dto);
        return Ok(result);
    }
    [HttpPost("send-voice/{receiverId}")]
    public async Task<IActionResult> SendVoice(string receiverId, [FromForm] SendVoiceMessageDto dto)
    {
        var sendDto = new SendMessageDto
        {
            Content = null,
            Media = dto.Voice,
            ReplyToMessageId = dto.ReplyToMessageId
        };

        var result = await _messageService.SendMessageAsync(CurrentUserId, receiverId, sendDto);

        await _hubContext.Clients.Group(receiverId).SendAsync("ReceiveMessage", result);
        await _hubContext.Clients.Group(CurrentUserId).SendAsync("ReceiveMessage", result);

        return Ok(result);
    }



    [HttpGet("conversations")]
    public async Task<IActionResult> GetMyConversations()
    {
        var result = await _messageService.GetMyConversationsAsync(CurrentUserId);
        return Ok(result);
    }
    [HttpGet("requests")]
    public async Task<IActionResult> GetMessageRequests()
    {
        var result = await _messageService.GetMessageRequestsAsync(CurrentUserId);
        return Ok(result);
    }

    [HttpPost("{conversationId}/accept-request")]
    public async Task<IActionResult> AcceptRequest(string conversationId)
    {
        await _messageService.AcceptMessageRequestAsync(conversationId, CurrentUserId);
        return Ok();
    }


    [HttpGet("{conversationId}")]
    public async Task<IActionResult> GetMessages(string conversationId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var result = await _messageService.GetMessagesAsync(conversationId, CurrentUserId, page, pageSize);
        return Ok(result);
    }

    [HttpPost("{conversationId}/mark-read")]
    public async Task<IActionResult> MarkAsRead(string conversationId)
    {
        await _messageService.MarkAsReadAsync(conversationId, CurrentUserId);
        return Ok();
    }
    [HttpPost("{messageId}/react")]
    public async Task<IActionResult> React(string messageId, [FromBody] string emoji)
    {
        var result = await _messageService.ReactToMessageAsync(messageId, CurrentUserId, emoji);
        return Ok(result);
    }

    [HttpDelete("{messageId}/react")]
    public async Task<IActionResult> RemoveReaction(string messageId)
    {
        await _messageService.RemoveReactionAsync(messageId, CurrentUserId);
        return Ok();
    }

    [HttpDelete("{messageId}")]
    public async Task<IActionResult> DeleteMessage(string messageId, [FromQuery] bool forEveryone = false)
    {
        await _messageService.DeleteMessageAsync(messageId, CurrentUserId, forEveryone);
        return Ok();
    }
    [HttpPost("{conversationId}/pin")]
    public async Task<IActionResult>Pin(string conversationId)
    {
        await _messageService.PinConversationAsync(CurrentUserId, conversationId);
        return Ok();
    }
    [HttpDelete("{conversationId}/pin")]
    public async Task<IActionResult> Unpin(string conversationId)
    {
        await _messageService.UnpinConversationAsync(CurrentUserId, conversationId);
        return Ok();
    }



}
