using System;
using System.Collections.Generic;
using System.Text;
using Visus.Cuid;

namespace FitLog.Domain.Entities
{
    public class Follow
    {
        public string Id { get; set; } = new Cuid2().ToString();

        public string FollowerId { get; set; } = string.Empty;
        public User Follower { get; set; } = null!;

        public string FollowingId { get; set; } = string.Empty;
        public User FollowingUser { get; set; } = null!;
        public bool IsAccepted { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
