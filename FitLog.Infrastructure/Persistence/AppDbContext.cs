using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace FitLog.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    private const string TableSuffix = "_kayra";
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Workout> Workouts => Set<Workout>();

    public DbSet<Like> Likes => Set<Like>();

    public DbSet<Comment> Comments => Set<Comment>();

    public DbSet<Follow> Follows => Set<Follow>();

    public DbSet<Tag> Tags => Set<Tag>();

    public DbSet<WorkoutTag> WorkoutTags => Set<WorkoutTag>();

    public DbSet<PersonalRecord> PersonelRecords => Set<PersonalRecord>();

    public DbSet<Group> Groups => Set<Group>();
    public DbSet<GroupMember> GroupMembers => Set<GroupMember>();   
    public DbSet<WorkoutTemplate> WorkoutTemplates => Set<WorkoutTemplate>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<BlockedUser> BlockedUsers => Set<BlockedUser>();   
    public DbSet<NotificationPreference> NotificationPreferences => Set<NotificationPreference>();
    public DbSet<Repost> Reposts => Set<Repost>();
    public DbSet<PasswordResetCode> PasswordResetCodes => Set<PasswordResetCode>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<MessageReaction> MessageReactions => Set<MessageReaction>();
    public DbSet<MessageDeletion> MessageDeletions => Set<MessageDeletion>();
    public DbSet<SavedWorkout> SavedWorkouts => Set<SavedWorkout>();
    public DbSet<UserAchievement> UserAchievements => Set<UserAchievement>();
    public DbSet<PinnedConversation> PinnedConversations => Set<PinnedConversation>();
    public DbSet<PremiumPayment> PremiumPayments => Set<PremiumPayment>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<EventParticipant> EventsParticipant => Set<EventParticipant>();
    public DbSet<CommentLike> CommentLike => Set<CommentLike>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        foreach(var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var tableName = entityType.GetTableName();
            if(tableName != null && !tableName.EndsWith(TableSuffix))
            {
                entityType.SetTableName(tableName + TableSuffix);
            }
        }


        base.OnModelCreating(modelBuilder);
    }

}