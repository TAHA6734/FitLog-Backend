using FitLog.Application.DTOs.User;
using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitLog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LeaderboardController : ControllerBase 
{
    private readonly IUserService _userService;
    public LeaderboardController(IUserService userService)
    {
        _userService = userService;
    }
    private string CurrentUserId =>
        User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpGet("distance")]
    public async Task<IActionResult> GetDistanceLeaderboard()
    {
        var result = await _userService.GetWeeklyDistanceLeaderboardAsync();
        return Ok(result);
    }
    [HttpGet("streak")]
    public async Task<IActionResult> GetStreakLeaderboard()
    {
        var result = await _userService.GetStreakLeaderboardAsync();
        return Ok(result);
    }
    [HttpPut("visibility")]
    public async Task<IActionResult> UpdateVisibility([FromBody] LeaderboardVisibilityDto dto)
    {
        await _userService.UpdateLeaderboardVisibilityAsync(CurrentUserId, dto.ShowOnLeaderboard);
        return Ok();
    }
}
