using FitLog.Application.DTOs.Comment;

namespace FitLog.Application.Interfaces;

public interface ICommentService
{
    Task<CommentResponseDto> AddCommentAsync(string userId, string workoutId, CreateCommentDto dto);
    Task<CommentResponseDto> UpdateCommentAsync(string commentId, string userId, UpdateCommentDto dto);

    Task DeleteCommentAsync(string commentId, string userId);
    Task<IEnumerable<CommentResponseDto>> GetCommentsForWorkoutAsync(string workoutId, string? requestingUserId);
    Task LikeCommentAsync(string commentId, string userId);
    Task UnlikeCommentAsync(string commentId, string userId);
}
