using FitLog.Application.DTOs.DevSeed;
using FitLog.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitLog.API.Controllers;

// ⚠️ Bu controller sadece geliştirme/sunum amaçlıdır.
// Yalnızca Development ortamında ve giriş yapmış kullanıcılar için çalışır; diğer ortamlarda 404 döner.
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DevSeedController : ControllerBase
{
    private readonly IDevSeedService _devSeedService;
    private readonly ILeaderboardCache _leaderboardCache;
    private readonly IWebHostEnvironment _environment;

    public DevSeedController(IDevSeedService devSeedService, ILeaderboardCache leaderboardCache, IWebHostEnvironment environment)
    {
        _environment = environment;
        _devSeedService = devSeedService;
        _leaderboardCache = leaderboardCache;
    }

    [HttpPost("run")]
    public async Task<IActionResult> Run([FromBody] SeedRequestDto dto)
    {
        if (!_environment.IsDevelopment())
            return NotFound();

        var result = await _devSeedService.SeedAsync(dto.TargetUsername);
        _leaderboardCache.InvalidateAll();   // seed sonrası bayat (boş) sıralama kalmasın
        return Ok(result);
    }

    [HttpDelete("clear")]
    public async Task<IActionResult> Clear()
    {
        if (!_environment.IsDevelopment())
            return NotFound();

        var result = await _devSeedService.ClearAsync();
        _leaderboardCache.InvalidateAll();
        return Ok(result);
    }
}