using System;
using System.Collections.Generic;
using System.Text;

namespace FitLog.Application.DTOs.Auth
{
    public class AuthResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public bool HasCompletedOnboarding { get; set; }
    }
}
