using System;
using System.Collections.Generic;
using System.Text;

namespace FitLog.Application.DTOs.Comment;

public class CommentResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string Username {  get; set; } = string.Empty;
    public string? UserProfilePhotoUrl {  get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsEdited { get; set; }
    public string? ParentCommentId { get; set; }
    public string? ReplyingToUsername { get; set; }
    public int LikeCount { get; set; }
    public bool IsLikedByCurrentUser { get; set; }
}
