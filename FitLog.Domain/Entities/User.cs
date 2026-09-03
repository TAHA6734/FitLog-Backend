using Visus.Cuid;
using FitLog.Domain.Enums;

namespace FitLog.Domain.Entities
{
    public class User
    {
        public string Id { get; set; } = new Cuid2().ToString();
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public string? ProfilePhotoUrl { get; set; }
        public string? CoverPhotoUrl { get; set; }
        public bool IsPremium { get; set; } = false; 
        public DateTime? PremiumSince { get; set; }
        public DateTime? PremiumExpiresAt { get; set; }
        public int CurrentStreak { get; set; }
        public int LongestStreak { get; set; }
        public DateTime? LastWorkoutDate { get; set; }

        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Workout> Workouts { get; set; } = new List<Workout>();
        public ICollection<Like> Likes { get; set; } = new List<Like>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();

        public ICollection<Follow> Following { get; set; } = new List<Follow>();
        public ICollection<Follow> Followers { get; set; } = new List<Follow>();
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public bool IsPrivate { get; set; } = false;
        public bool ShowOnLeaderboard { get; set; } = true;
        public bool HasCompletedOnboarding { get; set; } = false; 
        public  string? PreferredWorkoutTypes { get; set; }
        public string? FitnessGoal {  get; set; }
        public string? City { get; set; }
        public StatsVisibility StatsVisibility { get; set; } = StatsVisibility.Public;
    }
}
