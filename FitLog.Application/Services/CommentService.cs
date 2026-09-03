using FitLog.Application.DTOs.Comment;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Exceptions;
using FitLog.Domain.Interfaces;

namespace FitLog.Application.Services;

public class CommentService : ICommentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;
    private readonly IBlockService _blockService;

    public CommentService(IUnitOfWork unitOfWork, INotificationService notificationService, IBlockService blockService)
    {
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
        _blockService = blockService;
    }

    public async Task<CommentResponseDto> UpdateCommentAsync(string commentId, string userId, UpdateCommentDto dto)
    {
        var comment = await _unitOfWork.Comments.GetByIdAsync(commentId);
        if (comment == null)
            throw new NotFoundException("Comment", commentId);

        if (comment.UserId != userId)
            throw new UnauthorizedActionException("Bu yorumu düzenleme yetkiniz yok.");

        if (string.IsNullOrWhiteSpace(dto.Content))
            throw new ValidationException("Yorum boş olamaz.");

        comment.Content = dto.Content.Trim();
        comment.IsEdited = true;
        comment.EditedAt = DateTime.UtcNow;

        _unitOfWork.Comments.Update(comment);
        await _unitOfWork.SaveChangesAsync();

        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        var allLikes = await _unitOfWork.CommentLikes.GetAllAsync();

        return new CommentResponseDto
        {
            Id = comment.Id,
            UserId = comment.UserId,
            Username = user?.Username ?? "?",
            UserProfilePhotoUrl = user?.ProfilePhotoUrl,
            Content = comment.Content,
            IsEdited = comment.IsEdited,
            CreatedAt = comment.CreatedAt,
            ParentCommentId = comment.ParentCommentId,
            LikeCount = allLikes.Count(l => l.CommentId == commentId),
            IsLikedByCurrentUser = allLikes.Any(l => l.CommentId == commentId && l.UserId == userId),
        };
    }

    public async Task<CommentResponseDto> AddCommentAsync(string userId, string workoutId, CreateCommentDto dto)
    {
        var workout = await _unitOfWork.Workouts.GetByIdAsync(workoutId);
        if (workout == null)
            throw new NotFoundException("Workout", workoutId);

        var isBlocked = await _blockService.IsBlockedAsync(userId, workout.UserId);
        if (isBlocked)
            throw new UnauthorizedActionException("Bu antrenmanla etkileşime giremezsiniz.");

        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User", userId);

        Comment? parentComment = null;
        if (!string.IsNullOrEmpty(dto.ParentCommentId))
        {
            parentComment = await _unitOfWork.Comments.GetByIdAsync(dto.ParentCommentId);
            if (parentComment == null || parentComment.WorkoutId != workoutId)
                throw new ValidationException("Yanıt verilmek istenen yorum bulunamadı.");
        }

        var comment = new Comment
        {
            UserId = userId,
            WorkoutId = workoutId,
            Content = dto.Content,
            ParentCommentId = parentComment?.Id
        };

        await _unitOfWork.Comments.AddAsync(comment);
        await _unitOfWork.SaveChangesAsync();

        if (workout.UserId != userId)
        {
            await _notificationService.NotifyCommentAsync(workout.UserId, user.Username, userId, workoutId, dto.Content);
        }

        if (parentComment != null && parentComment.UserId != userId && parentComment.UserId != workout.UserId)
        {
            await _notificationService.NotifyCommentAsync(parentComment.UserId, user.Username, userId, workoutId, dto.Content);
        }

        var mentionedUsernames = ExtractMentions(dto.Content);
        if (mentionedUsernames.Any())
        {
            var allUsers = await _unitOfWork.Users.GetAllAsync();

            foreach (var username in mentionedUsernames.Distinct())
            {
                var mentionedUser = allUsers.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

                if (mentionedUser != null && mentionedUser.Id != userId && mentionedUser.Id != workout.UserId)
                {
                    var mentionBlocked = await _blockService.IsBlockedAsync(userId, mentionedUser.Id);
                    if (!mentionBlocked)
                    {
                        await _notificationService.NotifyMentionAsync(mentionedUser.Id, user.Username, userId, workoutId, dto.Content);
                    }
                }
            }
        }

        string? replyingToUsername = null;
        if (parentComment != null)
        {
            var parentAuthor = await _unitOfWork.Users.GetByIdAsync(parentComment.UserId);
            replyingToUsername = parentAuthor?.Username;
        }

        return new CommentResponseDto
        {
            Id = comment.Id,
            UserId = user.Id,
            Username = user.Username,
            UserProfilePhotoUrl = user.ProfilePhotoUrl,
            Content = comment.Content,
            CreatedAt = comment.CreatedAt,
            ParentCommentId = comment.ParentCommentId,
            ReplyingToUsername = replyingToUsername,
            LikeCount = 0,
            IsLikedByCurrentUser = false,
        };
    }

    private static List<string> ExtractMentions(string content)
    {
        var matches = System.Text.RegularExpressions.Regex.Matches(content, @"@(\w+)");
        return matches.Select(m => m.Groups[1].Value).ToList();
    }

    public async Task DeleteCommentAsync(string commentId, string userId)
    {
        var comment = await _unitOfWork.Comments.GetByIdAsync(commentId);
        if (comment == null)
            throw new NotFoundException("Comment", commentId);

        if (comment.UserId != userId)
            throw new UnauthorizedActionException("Bu yorumu silme yetkiniz yok.");

        // Bu yoruma verilmiş yanıtları da (varsa) birlikte sil
        var allComments = await _unitOfWork.Comments.GetAllAsync();
        var replies = allComments.Where(c => c.ParentCommentId == commentId).ToList();
        foreach (var reply in replies)
        {
            _unitOfWork.Comments.Delete(reply);
        }

        _unitOfWork.Comments.Delete(comment);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task LikeCommentAsync(string commentId, string userId)
    {
        var comment = await _unitOfWork.Comments.GetByIdAsync(commentId);
        if (comment == null)
            throw new NotFoundException("Comment", commentId);

        var allLikes = await _unitOfWork.CommentLikes.GetAllAsync();
        var alreadyLiked = allLikes.Any(l => l.CommentId == commentId && l.UserId == userId);
        if (alreadyLiked)
            return;

        var like = new CommentLike { CommentId = commentId, UserId = userId };
        await _unitOfWork.CommentLikes.AddAsync(like);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UnlikeCommentAsync(string commentId, string userId)
    {
        var allLikes = await _unitOfWork.CommentLikes.GetAllAsync();
        var like = allLikes.FirstOrDefault(l => l.CommentId == commentId && l.UserId == userId);
        if (like == null)
            return;

        _unitOfWork.CommentLikes.Delete(like);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<CommentResponseDto>> GetCommentsForWorkoutAsync(string workoutId, string? requestingUserId)
    {
        var workout = await _unitOfWork.Workouts.GetByIdAsync(workoutId);
        if (workout == null)
            throw new NotFoundException("Workout", workoutId);

        var owner = await _unitOfWork.Users.GetByIdAsync(workout.UserId);
        if (owner == null)
            throw new NotFoundException("User", workout.UserId);

        bool isOwnWorkout = requestingUserId == workout.UserId;

        if (!isOwnWorkout)
        {
            var isBlocked = await _blockService.IsBlockedAsync(requestingUserId ?? string.Empty, workout.UserId);
            if (isBlocked)
                throw new UnauthorizedActionException("Bu içeriği görüntüleyemezsiniz.");

            if (owner.IsPrivate)
            {
                var allFollows = await _unitOfWork.Follows.GetAllAsync();
                var isAcceptedFollower = requestingUserId != null &&
                allFollows.Any(f => f.FollowerId == requestingUserId && f.FollowingId == workout.UserId && f.IsAccepted);

                if (!isAcceptedFollower)
                    throw new UnauthorizedActionException("Bu içeriği görüntülemek için hesabı takip etmelisin.");
            }
        }

        var allComments = await _unitOfWork.Comments.GetAllAsync();
        var comments = allComments.Where(c => c.WorkoutId == workoutId).OrderBy(c => c.CreatedAt).ToList();

        var allCommentLikes = await _unitOfWork.CommentLikes.GetAllAsync();
        var commentIds = comments.Select(c => c.Id).ToHashSet();
        var relevantLikes = allCommentLikes.Where(l => commentIds.Contains(l.CommentId)).ToList();

        var commentsById = comments.ToDictionary(c => c.Id);

        var result = new List<CommentResponseDto>();
        foreach (var comment in comments)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(comment.UserId);

            string? replyingToUsername = null;
            if (!string.IsNullOrEmpty(comment.ParentCommentId) && commentsById.TryGetValue(comment.ParentCommentId, out var parent))
            {
                var parentAuthor = await _unitOfWork.Users.GetByIdAsync(parent.UserId);
                replyingToUsername = parentAuthor?.Username;
            }

            result.Add(new CommentResponseDto
            {
                Id = comment.Id,
                UserId = comment.UserId,
                Username = user?.Username ?? "Bilinmeyen",
                UserProfilePhotoUrl = user?.ProfilePhotoUrl,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt,
                IsEdited = comment.IsEdited,
                ParentCommentId = comment.ParentCommentId,
                ReplyingToUsername = replyingToUsername,
                LikeCount = relevantLikes.Count(l => l.CommentId == comment.Id),
                IsLikedByCurrentUser = requestingUserId != null && relevantLikes.Any(l => l.CommentId == comment.Id && l.UserId == requestingUserId),
            });
        }

        return result;
    }
}
