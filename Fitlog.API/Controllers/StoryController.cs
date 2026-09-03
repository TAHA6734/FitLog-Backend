using FitLog.Application.DTOs.Story;
using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitLog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StoryController : ControllerBase
{
    private readonly IStoryService _storyService;

    public StoryController(IStoryService storyService)
    {
        _storyService = storyService;
    }

    private string CurrentUserId =>
    User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateStoryDto dto)
    {
        var result = await _storyService.CreateAsync(CurrentUserId, dto);
        return Ok(result);
    }

    [HttpGet("feed")]
    public async Task<IActionResult> GetFeed()
    {
        var result = await _storyService.GetFeedStoriesAsync(CurrentUserId);
        return Ok(result);
    }

    [HttpPost("{storyId}/view")]
    public async Task<IActionResult> MarkViewed(string storyId)
    {
        await _storyService.MarkViewedAsync(storyId, CurrentUserId);
        return Ok();
    }

    [HttpGet("{storyId}/viewers")]
    public async Task<IActionResult> GetViewers(string storyId)
    {
        var result = await _storyService.GetViewersAsync(storyId, CurrentUserId);
        return Ok(result);
    }

    [HttpDelete("{storyId}")]
    public async Task<IActionResult> Delete(string storyId)
    {
        await _storyService.DeleteAsync(storyId, CurrentUserId);
        return NoContent();
    }
}





