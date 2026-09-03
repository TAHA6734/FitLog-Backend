using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitLog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ActivityController : ControllerBase
{
    private readonly IActivityService _activityService;
    private readonly ISavedWorkoutService _savedWorkoutService;

    public ActivityController(IActivityService activityService, ISavedWorkoutService savedWorkoutService)
    {
        _activityService = activityService;
        _savedWorkoutService = savedWorkoutService;
    }

    private string CurrentUserId =>
    User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpGet("liked")]
    public async Task<IActionResult> GetLiked()
    {
        var result = await _activityService.GetLikedWorkoutsAsync(CurrentUserId);
        return Ok(result);
    }

    [HttpGet("saved")]
    public async Task<IActionResult> GetSaved()
    {
        var result = await _savedWorkoutService.GetSavedWorkoutsAsync(CurrentUserId);
        return Ok(result);
    }

    [HttpGet("commented")]
    public async Task<IActionResult> GetCommented()
    {
        var result = await _activityService.GetCommentedWorkoutsAsync(CurrentUserId);
        return Ok(result);
    }
    [HttpGet("commented/{userId}")]
    public async Task<IActionResult> GetCommentedForUser(string userId)
    {
        var result = await _activityService.GetCommentedWorkoutsForProfileAsync(userId, CurrentUserId);
        return Ok(result);
    }
}

