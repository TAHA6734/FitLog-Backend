using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitLog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    private string CurrentUserId =>
    User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpGet]
    public async Task<IActionResult> GetMyNotifications()
    {
        var result = await _notificationService.GetUserNotificationsAsync(CurrentUserId);
        return Ok(result);
    }

    [HttpPost("mark-all-read")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        await _notificationService.MarkAllAsReadAsync(CurrentUserId);
        return Ok();
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount()
    {
        var count = await _notificationService.GetUnreadCountAsync(CurrentUserId);
        return Ok(new { count });
    }

    [HttpDelete("message-from/{fromUserId}")]
    public async Task<IActionResult> ClearMessageNotifications(string fromUserId)
    {
        await _notificationService.ClearMessageNotificationsAsync(CurrentUserId, fromUserId);
        return Ok();
    }

    [HttpDelete("{notificationId}")]
    public async Task<IActionResult> Delete(string notificationId)
    {
        await _notificationService.DeleteNotificationAsync(notificationId, CurrentUserId);
        return Ok();
    }

    [HttpPost("delete-batch")]
    public async Task<IActionResult> DeleteBatch([FromBody] List<string> notificationIds)
    {
        await _notificationService.DeleteNotificationsAsync(notificationIds, CurrentUserId);
        return Ok();
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteAll()
    {
        await _notificationService.DeleteAllNotificationsAsync(CurrentUserId);
        return Ok();
    }
}


