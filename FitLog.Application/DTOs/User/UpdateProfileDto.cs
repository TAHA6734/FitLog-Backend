using Microsoft.AspNetCore.Http;

namespace FitLog.Application.DTOs.User;

public class UpdateProfileDto
{
    public string? Bio {  get; set; }
    public IFormFile? ProfilePhoto { get; set; }
    public IFormFile? CoverPhoto { get; set; }
    public bool IsPrivate { get; set; }
    public string? City { get; set; }
}
