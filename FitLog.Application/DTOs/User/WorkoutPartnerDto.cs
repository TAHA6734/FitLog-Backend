using System;
using System.Collections.Generic;
using System.Text;

namespace FitLog.Application.DTOs.User;

public class WorkoutPartnerDto
{
    public string UserId { get; set; } = string.Empty;
    public string Username  { get; set; } = string.Empty;
    public string? ProfilePhotoUrl { get; set; }
    public string? City { get; set; }
    public int MatchScore { get; set; }
}
