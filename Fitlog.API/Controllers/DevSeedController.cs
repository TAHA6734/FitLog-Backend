using FitLog.Application.DTOs.DevSeed;
using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FitLog.API.Controllers;

// ⚠️ Bu controller sadece geliştirme/sunum amaçlıdır.
// Projeyi gerçek kullanıcılara açmadan önce mutlaka silin veya [Authorize(Roles="Admin")] ile kısıtlayın.
[ApiController]
[Route("api/[controller]")]
public class DevSeedController : ControllerBase
{
    private readonly IDevSeedService _devSeedService;

    public DevSeedController(IDevSeedService devSeedService)
    {
        _devSeedService = devSeedService;
    }

    [HttpPost("run")]
    public async Task<IActionResult> Run([FromBody] SeedRequestDto dto)
    {
        var result = await _devSeedService.SeedAsync(dto.TargetUsername);
        return Ok(result);
    }

    [HttpDelete("clear")]
    public async Task<IActionResult> Clear()
    {
        var result = await _devSeedService.ClearAsync();
        return Ok(result);
    }
}
