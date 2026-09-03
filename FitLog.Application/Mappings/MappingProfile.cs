using AutoMapper;
using FitLog.Application.DTOs.User;
using FitLog.Application.DTOs.Workout;
using FitLog.Domain.Entities;

namespace FitLog.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile() {

            CreateMap<User, UserProfileDto>()
                .ForMember(dest => dest.TotalWorkouts, opt => opt.MapFrom(src => src.Workouts.Count))
                 .ForMember(dest => dest.FollowerCount, opt => opt.MapFrom(src => src.Followers.Count(f=>f.IsAccepted)))
                  .ForMember(dest => dest.FollowingCount, opt => opt.MapFrom(src => src.Following.Count(f=>f.IsAccepted)));


            CreateMap<Workout , WorkoutResponseDto>()
                 .ForMember(dest=>dest.Username,opt=>opt.MapFrom(src=>src.User.Username))
                 .ForMember(dest => dest.UserProfilePhotoUrl,opt=>opt.MapFrom(src=>src.User.ProfilePhotoUrl))
                 .ForMember(dest=>dest.UserIsPremium,opt=>opt.MapFrom(src=>src.User.IsPremium))
                 .ForMember(dest => dest.LikeCount, opt => opt.MapFrom(src => src.Likes.Count))
                 .ForMember(dest => dest.CommentCount, opt => opt.MapFrom(src => src.Comments.Count))
                 .ForMember(dest => dest.IsLikedByCurrentUser, opt => opt.Ignore());

        }
    }
}
