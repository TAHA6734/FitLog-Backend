using System;
using System.Collections.Generic;
using System.Text;

namespace FitLog.Application.DTOs.Comment;

public class CreateCommentDto
{
    public string Content { get; set; } = string.Empty;
    public string? ParentCommentId { get; set; }
}
