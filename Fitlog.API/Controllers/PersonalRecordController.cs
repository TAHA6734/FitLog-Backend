using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace FitLog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PersonalRecordController : ControllerBase
{
    private readonly IPersonalRecordService _personalRecordService;
    public PersonalRecordController(IPersonalRecordService personalRecordService)
    {
        _personalRecordService = personalRecordService;
    }

    private string CurrentUserId =>
        User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpGet("me")]
    public async Task<IActionResult> GetMyRecords()
    {
        var result = await _personalRecordService.GetUserRecordsAsync(CurrentUserId);
        return Ok(result);
    }
}
