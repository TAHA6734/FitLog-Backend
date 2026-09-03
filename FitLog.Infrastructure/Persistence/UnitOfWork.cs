using FitLog.Domain.Entities;
using FitLog.Domain.Interfaces;
using FitLog.Infrastructure.Persistence.Repositories;

namespace FitLog.Infrastructure.Persistence;

public class UnitOfWork :IUnitOfWork
{
    private readonly AppDbContext _context;


    private IUserRepository? _users;
    private IWorkoutRepository? _workouts;
    private IFollowRepository? _follows;
    private ILikeRepository? _likes;
    private IGenericRepository<Comment>? _comments;
    private IGenericRepository<CommentLike>? _commentLikes;
    private IGenericRepository<Tag>? _tags;
    private IGenericRepository<PersonalRecord>? _personalRecords;
    private IGroupRepository? _groups;
    private IGenericRepository<GroupMember>? _groupsMember;
    private IGenericRepository<WorkoutTemplate>? _workoutsTemplate;
    private IConversationRepository? _conversation;
    private IMessageRepository? _messages;
    private IGenericRepository<BlockedUser>? _blockedUsers;
    private IGenericRepository<NotificationPreference>? _notificationPreferences;
    private IGenericRepository<Repost>? _reposts;
    private IGenericRepository<PasswordResetCode>? _passwordResetCode;
    private IGenericRepository<Notification>? _notifications;
    private IGenericRepository<MessageReaction>? _messageReactions;
    private IGenericRepository<MessageDeletion>? _messageDeletions;
    private IGenericRepository<SavedWorkout>? _savedWorkouts;
    private IGenericRepository<UserAchievement>? _userAchievements;
    private IGenericRepository<PinnedConversation>? _pinnedConversations;
    private IGenericRepository<PremiumPayment>? _premiumPayments;
    private IGenericRepository<Story>? _stories;
    private IGenericRepository<StoryView>? _storyViews;
    private IEventRepository? _events;
    private IGenericRepository<EventParticipant>? _eventParticipants;
    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public IUserRepository Users => _users ??= new UserRepository(_context);
    public IWorkoutRepository Workouts => _workouts ??= new WorkoutRepository(_context);
    public IFollowRepository Follows => _follows ??= new FollowRepository(_context);
    public ILikeRepository Likes => _likes ??= new LikeRepository(_context);
    public IGenericRepository<Comment> Comments => _comments ??= new GenericRepository<Comment>(_context);
    public IGenericRepository<CommentLike> CommentLikes => _commentLikes ??= new GenericRepository<CommentLike>(_context);
    public IGenericRepository<Tag> Tags => _tags ??= new GenericRepository<Tag>(_context);
    public IGenericRepository<PersonalRecord> PersonalRecords => _personalRecords ??= new GenericRepository<PersonalRecord>(_context);
    public IGroupRepository Groups =>_groups ??= new GroupRepository(_context);
    public IGenericRepository<GroupMember> GroupMembers => _groupsMember ??= new GenericRepository<GroupMember>(_context);
    public IGenericRepository<WorkoutTemplate> WorkoutTemplates => _workoutsTemplate ??= new GenericRepository<WorkoutTemplate>(_context);
    public IConversationRepository Conversations => _conversation ??= new ConversationRepository(_context);
    public IMessageRepository Messages => _messages ??= new MessageRepository(_context);
    public IGenericRepository<BlockedUser> BlockedUsers => _blockedUsers ??= new GenericRepository<BlockedUser>(_context);
    public IGenericRepository<NotificationPreference> NotificationPreferences => _notificationPreferences ??= new GenericRepository<NotificationPreference>(_context);
    public IGenericRepository<Repost> Reposts => _reposts ??= new GenericRepository<Repost>(_context);
    public IGenericRepository<PasswordResetCode> PasswordResetCodes=> _passwordResetCode ??= new GenericRepository<PasswordResetCode>(_context);
    public IGenericRepository<Notification> Notifications => _notifications ??= new GenericRepository<Notification>(_context);
    public IGenericRepository<MessageReaction> MessageReactions => _messageReactions ??= new GenericRepository<MessageReaction>(_context);
    public IGenericRepository<MessageDeletion> MessageDeletions => _messageDeletions ??= new GenericRepository<MessageDeletion>(_context);
    public IGenericRepository<SavedWorkout> SavedWorkouts => _savedWorkouts ??= new GenericRepository<SavedWorkout>(_context);
    public IGenericRepository<UserAchievement> UserAchievements => _userAchievements ??= new GenericRepository<UserAchievement>(_context);
    public IGenericRepository<PinnedConversation> PinnedConversations => _pinnedConversations ??= new GenericRepository<PinnedConversation>(_context);
    public IGenericRepository<PremiumPayment> PremiumPayments => _premiumPayments ??= new GenericRepository<PremiumPayment>(_context);
    public IGenericRepository<Story> Stories => _stories ??= new GenericRepository<Story>(_context);
    public IGenericRepository<StoryView> StoryViews => _storyViews ??= new GenericRepository<StoryView>(_context);
    public IEventRepository Events => _events ??=new EventRepository(_context);
    public IGenericRepository<EventParticipant> EventParticipants => _eventParticipants ??= new GenericRepository<EventParticipant>(_context);
    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
    public void Dispose()
    {
        _context.Dispose();
    }
}
