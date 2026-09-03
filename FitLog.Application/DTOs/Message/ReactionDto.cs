using System;
using System.Collections.Generic;
using System.Text;

namespace FitLog.Application.DTOs.Message;

public class ReactionDto
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Emoji { get; set; } = string.Empty;
}
