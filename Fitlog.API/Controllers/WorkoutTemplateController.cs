using FitLog.Application.DTOs.WorkoutTemplate;
using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitLog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WorkoutTemplateController : ControllerBase
{
    private readonly IWorkoutTemplateService _templateService;

    public WorkoutTemplateController(IWorkoutTemplateService templateService)
    {
        _templateService = templateService;
    }

    private string CurrentUserId =>
    User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWorkoutTemplateDto dto)
    {
        var result = await _templateService.CreateAsync(CurrentUserId, dto);
        return Ok(result);
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMyTemplates()
    {
        var result = await _templateService.GetUserTemplatesAsync(CurrentUserId);
        return Ok(result);
    }

    [HttpDelete("{templateId}")]
    public async Task<IActionResult> Delete(string templateId)
    {
        await _templateService.DeleteAsync(templateId, CurrentUserId);
        return Ok();
    }

    [HttpPost("{templateId}/use")]
    public async Task<IActionResult> UseTemplate(string templateId)
    {
        var result = await _templateService.CreateWorkoutFromTemplateAsync(CurrentUserId, templateId);
        return Ok(result);
    }
}
