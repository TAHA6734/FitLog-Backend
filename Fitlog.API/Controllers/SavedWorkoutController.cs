using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitLog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SavedWorkoutController : ControllerBase
{
    private readonly ISavedWorkoutService _savedWorkoutService;

    public SavedWorkoutController(ISavedWorkoutService savedWorkoutService)
    {
        _savedWorkoutService = savedWorkoutService;
    }

    private string CurrentUserId =>
    User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpPost("{workoutId}")]
    public async Task<IActionResult> Save(string workoutId)
    {
        await _savedWorkoutService.SaveAsync(CurrentUserId, workoutId);
        return Ok();
    }

    [HttpDelete("{workoutId}")]
    public async Task<IActionResult> Unsave(string workoutId)
    {
        await _savedWorkoutService.UnsaveAsync(CurrentUserId, workoutId);
        return Ok();
    }

    [HttpGet("{workoutId}/is-saved")]
    public async Task<IActionResult> IsSaved(string workoutId)
    {
        var result = await _savedWorkoutService.IsSavedAsync(CurrentUserId, workoutId);
        return Ok(new { isSaved = result });
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMySavedWorkouts()
    {
        var result = await _savedWorkoutService.GetSavedWorkoutsAsync(CurrentUserId);
        return Ok(result);
    }
}
