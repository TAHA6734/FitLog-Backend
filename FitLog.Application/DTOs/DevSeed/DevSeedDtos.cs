namespace FitLog.Application.DTOs.DevSeed;

public class SeedRequestDto
{
    public string? TargetUsername { get; set; }
}

public class SeedResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public Dictionary<string, int> Counts { get; set; } = new();
}



