using FitLog.Application.DTOs.DevSeed;

namespace FitLog.Application.Interfaces;

public interface IDevSeedService
{
    Task<SeedResultDto> SeedAsync(string? targetUsername);
    Task<SeedResultDto> ClearAsync();
}

