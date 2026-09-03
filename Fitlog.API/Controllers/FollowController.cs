using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitLog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FollowController : ControllerBase
{
    private readonly IFollowService _followService;

    public FollowController(IFollowService followService)
    {
        _followService = followService;
    }

    private string CurrentUserId =>
    User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpPost("{userId}")]
    public async Task<IActionResult> Follow(string userId)
    {
        await _followService.FollowUserAsync(CurrentUserId, userId);
        return Ok();
    }

    [HttpDelete("{userId}")]
    public async Task<IActionResult> Unfollow(string userId)
    {
        await _followService.UnfollowUserAsync(CurrentUserId, userId);
        return Ok();
    }

    [HttpGet("{userId}/is-following")]
    public async Task<IActionResult> IsFollowing(string userId)
    {
        var result = await _followService.IsFollowingAsync(CurrentUserId, userId);
        return Ok(new { isFollowing = result });
    }

    [HttpGet("{userId}/status")]
    public async Task<IActionResult> GetStatus(string userId)
    {
        var result = await _followService.GetFollowStatusAsync(CurrentUserId, userId);
        return Ok(new { status = result });
    }

    [HttpGet("requests")]
    public async Task<IActionResult> GetPendingRequests()
    {
        var result = await _followService.GetPendingRequestsAsync(CurrentUserId);
        return Ok(result);
    }

    [HttpPost("requests/{requesterId}/accept")]
    public async Task<IActionResult> AcceptRequest(string requesterId)
    {
        await _followService.AcceptFollowRequestAsync(CurrentUserId, requesterId);
        return Ok();
    }

    [HttpPost("requests/{requesterId}/reject")]
    public async Task<IActionResult> RejectRequest(string requesterId)
    {
        await _followService.RejectFollowRequestAsync(CurrentUserId, requesterId);
        return Ok();
    }

    [HttpGet("{userId}/followers")]
    public async Task<IActionResult> GetFollowers(string userId)
    {
        var result = await _followService.GetFollowersAsync(userId, CurrentUserId);
        return Ok(result);
    }

    [HttpGet("{userId}/following")]
    public async Task<IActionResult> GetFollowing(string userId)
    {
        var result = await _followService.GetFollowingAsync(userId, CurrentUserId);
        return Ok(result);
    }

    [HttpDelete("followers/{followerId}")]
    public async Task<IActionResult> RemoveFollower(string followerId)
    {
        await _followService.RemoveFollowerAsync(CurrentUserId, followerId);
        return Ok();
    }

}

