using FitLog.Application.DTOs.Repost;
using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitLog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RepostController : ControllerBase
{
    private readonly IRepostService _repostService;

    public RepostController(IRepostService repostService)
    {
        _repostService = repostService;
    }

    private string CurrentUserId =>
    User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpPost("{workoutId}")]
    public async Task<IActionResult> Create(string workoutId, [FromBody] CreateRepostDto dto)
    {
        var result = await _repostService.CreateAsync(CurrentUserId, workoutId, dto);
        return Ok(result);
    }

    [HttpDelete("{repostId}")]
    public async Task<IActionResult> Delete(string repostId)
    {
        await _repostService.DeleteAsync(repostId, CurrentUserId);
        return Ok();
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMyReposts()
    {
        var result = await _repostService.GetUserRepostsAsync(CurrentUserId);
        return Ok(result);
    }
}
