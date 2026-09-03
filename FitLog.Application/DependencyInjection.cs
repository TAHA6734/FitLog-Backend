using FitLog.Application.Interfaces;
using FitLog.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace FitLog.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services) { 
        
            services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IWorkoutService,WorkoutService>();
            services.AddScoped<IFollowService,FollowService>();
            services.AddScoped<ILikeService, LikeService>();
            services.AddScoped<ICommentService, CommentService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IGroupService, GroupService>();
            services.AddScoped<IPersonalRecordService, PersonalRecordService>();
            services.AddScoped<IWorkoutTemplateService , WorkoutTemplateService>();
            services.AddScoped<IMessageService, MessageService>();
            services.AddScoped<IBlockService,BlockService>();
            services.AddScoped<IRepostService, RepostService>();
            services.AddScoped<IFeedService,FeedService>();
            services.AddScoped<INotificationPreferenceService, NotificationPreferenceService>();
            services.AddScoped<ISavedWorkoutService, SavedWorkoutService>();
            services.AddScoped<IActivityService, ActivityService>();
            services.AddScoped<IAchievementService, AchievementService>();
            services.AddScoped<IPremiumPaymentService, PremiumPaymentService>();
            services.AddScoped<IStoryService, StoryService>();
            services.AddScoped<IDevSeedService, DevSeedService>();
            services.AddScoped<IGroupService,GroupService>();
            services.AddScoped<IEventService, EventService>();
            


            return services;
        
        }
    }
}
