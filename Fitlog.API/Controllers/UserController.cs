using FitLog.Application.DTOs.User;
using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitLog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly INotificationPreferenceService _notificationPreferenceService;

    private readonly IWebHostEnvironment _environment;

    public UserController(IUserService userService, INotificationPreferenceService notificationPreferenceService, IWebHostEnvironment environment)
    {
        _environment = environment;
        _userService = userService;
        _notificationPreferenceService = notificationPreferenceService;
    }

    private string CurrentUserId =>
    User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile()
    {
        var result = await _userService.GetProfileAsync(CurrentUserId, CurrentUserId);
        return Ok(result);
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetProfile(string userId)
    {
        var result = await _userService.GetProfileAsync(userId, CurrentUserId);
        return Ok(result);
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateMyProfile([FromForm] UpdateProfileDto dto)
    {
        var result = await _userService.UpdateProfileAsync(CurrentUserId, dto);
        return Ok(result);
    }

    [HttpPut("me/privacy")]
    public async Task<IActionResult> UpdatePrivacy([FromBody] UpdatePrivacyDto dto)
    {
        await _userService.UpdatePrivacyAsync(CurrentUserId, dto.IsPrivate);
        return Ok();
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return Ok(Array.Empty<object>());

        var result = await _userService.SearchUsersAsync(query);
        return Ok(result);
    }

    [HttpGet("me/weekly-summary")]
    public async Task<IActionResult> GetWeeklySummary()
    {
        var result = await _userService.GetWeeklySummaryAsync(CurrentUserId);
        return Ok(result);
    }

    [HttpPost("me/onboarding")]
    public async Task<IActionResult> CompleteOnboarding([FromBody] CompleteOnboardingDto dto)
    {
        await _userService.CompleteOnboardingAsync(CurrentUserId, dto);
        return Ok();
    }

    [HttpGet("me/onboarding-status")]
    public async Task<IActionResult> GetOnboardingStatus()
    {
        var result = await _userService.HasCompletedOnboardingAsync(CurrentUserId);
        return Ok(new { hasCompletedOnboarding = result });
    }

    [HttpGet("workout-partners")]
    public async Task<IActionResult> GetWorkoutPartnerSuggestions()
    {
        var result = await _userService.GetWorkoutPartnerSuggestionsAsync(CurrentUserId);
        return Ok(result);
    }

    [HttpPut("me/stats-visibility")]
    public async Task<IActionResult> UpdateStatsVisibility([FromBody] UpdateStatsVisibilityDto dto)
    {
        await _userService.UpdateStatsVisibilityAsync(CurrentUserId, dto.Visibility);
        return Ok();
    }

    [HttpGet("me/notification-preferences")]
    public async Task<IActionResult> GetNotificationPreferences()
    {
        var result = await _notificationPreferenceService.GetPreferencesAsync(CurrentUserId);
        return Ok(result);
    }

    [HttpPut("me/notification-preferences")]
    public async Task<IActionResult> UpdateNotificationPreferences([FromBody] NotificationPreferenceDto dto)
    {
        var result = await _notificationPreferenceService.UpdatePreferencesAsync(CurrentUserId, dto);
        return Ok(result);
    }
    [HttpPut("me/premium")]
    public async Task<IActionResult> SetPremium([FromBody] SetPremiumDto dto)
    {
        // Ücretsiz premium açma anahtarı sadece geliştirme ortamında çalışır;
        // gerçek ortamda premium yalnızca ödeme (PaymentController) ile alınır.
        if (!_environment.IsDevelopment())
            return NotFound();

        await _userService.SetPremiumAsync(CurrentUserId, dto.IsPremium);
        return Ok();
    }

    [HttpPut("me/cover-theme")]
    public async Task<IActionResult> SetCoverTheme([FromBody] SetCoverThemeDto dto)
    {
        await _userService.SetCoverThemeAsync(CurrentUserId, dto.Theme);
        return Ok();
    }


}
