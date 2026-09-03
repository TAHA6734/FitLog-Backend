using FitLog.Domain.Entities;

namespace FitLog.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IWorkoutRepository Workouts { get; }
    IFollowRepository Follows { get; }
    ILikeRepository Likes { get; }
    IGenericRepository<Comment> Comments { get; }
    IGenericRepository<CommentLike> CommentLikes { get; }
    IGenericRepository<Tag> Tags { get; }
    IGenericRepository<PersonalRecord> PersonalRecords { get; }
    IGroupRepository Groups { get; }
    IGenericRepository<GroupMember> GroupMembers { get; }
    IGenericRepository<WorkoutTemplate> WorkoutTemplates { get; }
    IConversationRepository Conversations { get; }
    IMessageRepository Messages { get; }
    IGenericRepository<BlockedUser> BlockedUsers { get; }   
    IGenericRepository<NotificationPreference> NotificationPreferences { get; }
    IGenericRepository<Repost> Reposts { get; }
    IGenericRepository<PasswordResetCode> PasswordResetCodes { get; }
    IGenericRepository<Notification> Notifications { get; }
    IGenericRepository<MessageReaction> MessageReactions { get; }
    IGenericRepository<MessageDeletion> MessageDeletions { get; }
    IGenericRepository<SavedWorkout> SavedWorkouts { get; }
    IGenericRepository<UserAchievement> UserAchievements { get; }
    IGenericRepository<PinnedConversation> PinnedConversations { get; }
    IGenericRepository<PremiumPayment> PremiumPayments { get; }
    IGenericRepository<Story> Stories { get; }
    IGenericRepository<StoryView> StoryViews {  get; }
    IEventRepository Events { get; }
    IGenericRepository<EventParticipant> EventParticipants { get; }


    Task<int> SaveChangesAsync();

}
