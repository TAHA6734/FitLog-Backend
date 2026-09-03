using System;
using System.Collections.Generic;
using System.Text;

namespace FitLog.Application.DTOs.User
{
    public class UserProfileDto
    {
        public string Id { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string? Bio {  get; set; }
        public string? ProfilePhotoUrl { get; set; }
        public string? CoverPhotoUrl { get; set; }
        public bool IsPremium { get; set; }
        public DateTime? PremiumExpiresAt { get; set; }
        public int TotalWorkouts { get; set; }
        public int CurrentStreak { get; set; }
        public int FollowerCount { get; set; }
        public int FollowingCount { get; set; }
        public bool IsPrivate { get; set; }
        public string StatsVisibility { get; set; } = string.Empty;
        public bool CanViewStats { get; set; }
        public string FollowStatus { get; set; } = "none";
    }
}
