using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitLog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TagController : ControllerBase
{
    private readonly IWorkoutService _workoutService;

    public TagController(IWorkoutService workoutService)
    {
        _workoutService = workoutService;
    }

    private string CurrentUserId =>
    User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpGet("{tagName}/workouts")]
    public async Task<IActionResult> GetWorkoutsByTag(string tagName)
    {
        var result = await _workoutService.GetByTagAsync(tagName, CurrentUserId);
        return Ok(result);
    }
}

