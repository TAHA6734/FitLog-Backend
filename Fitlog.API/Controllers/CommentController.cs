using FitLog.Application.DTOs.Comment;
using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitLog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CommentController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    private string CurrentUserId =>
    User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpPost("{workoutId}")]
    public async Task<IActionResult> Add(string workoutId, [FromBody] CreateCommentDto dto)
    {
        var result = await _commentService.AddCommentAsync(CurrentUserId, workoutId, dto);
        return Ok(result);
    }

    [HttpDelete("{commentId}")]
    public async Task<IActionResult> Delete(string commentId)
    {
        await _commentService.DeleteCommentAsync(commentId, CurrentUserId);
        return Ok();
    }


    [HttpGet("workout/{workoutId}")]
    public async Task<IActionResult> GetForWorkout(string workoutId)
    {
        var result = await _commentService.GetCommentsForWorkoutAsync(workoutId, CurrentUserId);
        return Ok(result);
    }
    [HttpPut("{commentId}")]
    public async Task<IActionResult> Update(string commentId, [FromBody] UpdateCommentDto dto)
    {
        var result = await _commentService.UpdateCommentAsync(commentId, CurrentUserId, dto);
        return Ok(result);
    }
    [HttpPost("{commentId}/like")]
    public async Task<IActionResult> Like(string commentId)
    {
        await _commentService.LikeCommentAsync(commentId, CurrentUserId);
        return Ok();
    }

    [HttpDelete("{commentId}/like")]
    public async Task<IActionResult> Unlike(string commentId)
    {
        await _commentService.UnlikeCommentAsync(commentId, CurrentUserId);
        return Ok();
    }


}
