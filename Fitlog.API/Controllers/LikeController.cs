using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;



namespace FitLog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LikeController : ControllerBase
{
    private readonly ILikeService _likeService;

    public LikeController(ILikeService likeService)
    {
        _likeService = likeService;
    }
    private string CurrentUserId =>
        User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;


    [HttpPost("{workoutId}")]
    public async Task<IActionResult> Like(string workoutId)
    {
        await _likeService.LikeWorkoutAsync(CurrentUserId, workoutId);
        return Ok();
    }
    [HttpDelete("{workoutId}")]
    public async Task <IActionResult>Unlike(string workoutId)
    {
        await _likeService.UnlikeWorkoutAsync(CurrentUserId, workoutId);
        return Ok();
    }
}
