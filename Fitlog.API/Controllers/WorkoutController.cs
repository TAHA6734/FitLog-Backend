using FitLog.Application.DTOs.Workout;
using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitLog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WorkoutController : ControllerBase
{
    private readonly IWorkoutService _workoutService;

    public WorkoutController(IWorkoutService workoutService)
    {
        _workoutService = workoutService;
    }

    private string CurrentUserId =>
    User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateWorkoutDto dto)
    {
        var result = await _workoutService.CreateAsync(CurrentUserId, dto);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await _workoutService.GetByIdAsync(id, CurrentUserId);
        return Ok(result);
    }

    [HttpGet("feed")]
    public async Task<IActionResult> GetFeed([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string sortBy = "chronological")
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);
        var result = await _workoutService.GetFeedAsync(CurrentUserId, page, pageSize, sortBy);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await _workoutService.DeleteAsync(id, CurrentUserId);
        return NoContent();
    }
    [HttpGet("my-workouts")]
    public async Task<IActionResult> GetMyWorkouts()
    {
        var result = await _workoutService.GetByUserIdAsync(CurrentUserId);
        return Ok(result);
    }
    [HttpGet("by-type/{type}")]
    public async Task<IActionResult> GetByType(FitLog.Domain.Enums.WorkoutType type)
    {
        var result = await _workoutService.GetByTypeAsync(type, CurrentUserId);
        return Ok(result);
    }




    [HttpPut("{id}")]
    public async Task<IActionResult>Update(string id , [FromForm]UpdateWorkoutDto dto)
    {
        var result = await _workoutService.UpdateAsync(id,CurrentUserId,dto);
        return Ok(result);
    }
    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUserIdPublic(string userId)
    {
        var results = await _workoutService.GetByUserIdPublicAsync(userId, CurrentUserId);
        return Ok(results);
    }
}







