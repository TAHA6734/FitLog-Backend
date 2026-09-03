using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitLog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BlockController : ControllerBase
{
    private readonly IBlockService _blockService;

    public BlockController(IBlockService blockService)
    {
        _blockService = blockService;
    }

    private string CurrentUserId =>
    User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpPost("{userId}")]
    public async Task<IActionResult> Block(string userId)
    {
        await _blockService.BlockUserAsync(CurrentUserId, userId);
        return Ok();
    }

    [HttpDelete("{userId}")]
    public async Task<IActionResult> Unblock(string userId)
    {
        await _blockService.UnblockUserAsync(CurrentUserId, userId);
        return Ok();
    }

    [HttpGet("{userId}/is-blocked")]
    public async Task<IActionResult> IsBlocked(string userId)
    {
        var result = await _blockService.IsBlockedAsync(CurrentUserId, userId);
        return Ok(new { isBlocked = result });
    }
    [HttpGet("blocked")]
    public async Task<IActionResult> GetBlockedUsers()
    {
        var result = await _blockService.GetBlockedUsersAsync(CurrentUserId);
        return Ok(result);
    }
}
