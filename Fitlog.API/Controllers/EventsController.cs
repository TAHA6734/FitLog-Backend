using FitLog.Application.DTOs.Event;
using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitLog.API.Controllers;

[ApiController]
[Route("api/Group/{groupId}/[controller]")]
[Authorize]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    private string CurrentUserId =>
    User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpPost]
    public async Task<IActionResult> Create(string groupId, [FromBody] CreateEventDto dto)
    {
        var result = await _eventService.CreateAsync(groupId, CurrentUserId, dto);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetByGroup(string groupId)
    {
        var result = await _eventService.GetByGroupIdAsync(groupId, CurrentUserId);
        return Ok(result);
    }

    [HttpGet("{eventId}")]
    public async Task<IActionResult> GetById(string groupId, string eventId)
    {
        var result = await _eventService.GetByIdAsync(eventId, CurrentUserId);
        return Ok(result);
    }

    [HttpPost("{eventId}/respond")]
    public async Task<IActionResult> Respond(string groupId, string eventId, [FromBody] RespondToEventDto dto)
    {
        await _eventService.RespondAsync(eventId, CurrentUserId, dto);
        return Ok();
    }

    [HttpDelete("{eventId}")]
    public async Task<IActionResult> Delete(string groupId, string eventId)
    {
        await _eventService.DeleteAsync(eventId, CurrentUserId);
        return Ok();
    }
}

