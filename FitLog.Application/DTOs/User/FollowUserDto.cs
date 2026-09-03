using System;
using System.Collections.Generic;
using System.Text;

namespace FitLog.Application.DTOs.User;

public class FollowUserDto
{
    public string Id { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? ProfilePhotoUrl { get; set; }
    public bool IsFollowedByMe { get; set; }
}
