using System;
using System.Collections.Generic;
using System.Text;

namespace FitLog.Application.DTOs.Auth;

public class GoogleLoginDto
{
    public string IdToken { get; set; } = string.Empty;
}
