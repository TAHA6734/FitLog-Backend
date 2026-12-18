using FitLog.Application.DTOs.Group;
using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitLog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GroupController : ControllerBase
{
    private readonly IGroupService _groupService;

    public GroupController(IGroupService groupService)
    {
        _groupService = groupService;
    }

    private string CurrentUserId =>
    User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateGroupDto dto)
    {
        var result = await _groupService.CreateAsync(CurrentUserId, dto);
        return Ok(result);
    }

    [HttpGet("{groupId}")]
    public async Task<IActionResult> GetById(string groupId)
    {
        var result = await _groupService.GetByIdAsync(groupId);
        return Ok(result);
    }

    [HttpGet("my-groups")]
    public async Task<IActionResult> GetMyGroups()
    {
        var result = await _groupService.GetMyGroupsAsync(CurrentUserId);
        return Ok(result);
    }

    [HttpGet("{groupId}/members")]
    public async Task<IActionResult> GetMembers(string groupId)
    {
        var result = await _groupService.GetMembersAsync(groupId);
        return Ok(result);
    }

    [HttpPost("{groupId}/join")]
    public async Task<IActionResult> Join(string groupId)
    {
        await _groupService.JoinAsync(groupId, CurrentUserId);
        return Ok();
    }

    [HttpPost("{groupId}/leave")]
    public async Task<IActionResult> Leave(string groupId)
    {
        await _groupService.LeaveAsync(groupId, CurrentUserId);
        return Ok();
    }

    [HttpDelete("{groupId}")]
    public async Task<IActionResult> Delete(string groupId)
    {
        await _groupService.DeleteAsync(groupId, CurrentUserId);
        return Ok();
    }
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return Ok(Array.Empty<object>());

        var result = await _groupService.SearchGroupsAsync(query);
        return Ok(result);
    }

    [HttpDelete("{groupId}/members/{userId}")]
    public async Task<IActionResult> KickMember(string groupId, string userId)
    {
        await _groupService.KickMemberAsync(groupId, CurrentUserId, userId);
        return Ok();
    }
}




