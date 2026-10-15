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
    private readonly ILeaderboardCache _cache;

    public LeaderboardController(IUserService userService, ILeaderboardCache cache)
    { _userService = userService; _cache = cache; }

    private string CurrentUserId =>
        User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpGet("distance")]
    public Task<IActionResult> GetDistanceLeaderboard() =>
        ServeAsync<LeaderboardEntryDto>(LeaderboardCacheKeys.Distance, () => _userService.GetWeeklyDistanceLeaderboardAsync());

    [HttpGet("streak")]
    public Task<IActionResult> GetStreakLeaderboard() =>
        ServeAsync<LeaderboardEntryDto>(LeaderboardCacheKeys.Streak, () => _userService.GetStreakLeaderboardAsync());

    [HttpGet("development-score")]
    public Task<IActionResult> GetDevelopmentScoreLeaderboard() =>
        ServeAsync<DevelopmentScoreEntryDto>(LeaderboardCacheKeys.DevelopmentScore, () => _userService.GetWeeklyDevelopmentScoreLeaderboardAsync());

    [HttpPut("visibility")]
    public async Task<IActionResult> UpdateVisibility([FromBody] LeaderboardVisibilityDto dto)
    {
        await _userService.UpdateLeaderboardVisibilityAsync(CurrentUserId, dto.ShowOnLeaderboard);
        _cache.InvalidateAll();
        return Ok();
    }

    private async Task<IActionResult> ServeAsync<T>(string key, Func<Task<IEnumerable<T>>> compute)
    {
        if (_cache.TryGet<List<T>>(key, out var cached, out var computedAtUtc))
        {
            Response.Headers["X-Cache"] = "HIT";
            Response.Headers["X-Cache-Computed-At"] = computedAtUtc.ToString("O");
            return Ok(cached);
        }
        var fresh = (await compute()).ToList();
        _cache.Set(key, fresh);
        Response.Headers["X-Cache"] = "MISS";
        return Ok(fresh);
    }
}