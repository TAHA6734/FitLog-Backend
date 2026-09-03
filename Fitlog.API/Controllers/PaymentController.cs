using FitLog.Application.DTOs.Payment;
using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitLog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentController : ControllerBase
{
    private readonly IPremiumPaymentService _premiumPaymentService;

    public PaymentController(IPremiumPaymentService premiumPaymentService)
    {
        _premiumPaymentService = premiumPaymentService;
    }

    private string CurrentUserId =>
    User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!;

    [HttpPost("premium/purchase")]
    public async Task<IActionResult> PurchasePremium([FromBody] InitiatePremiumPaymentDto dto)
    {
        var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "85.34.78.112";
        var result = await _premiumPaymentService.ProcessPaymentAsync(CurrentUserId, dto, clientIp);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }
}

