using System;
using System.Collections.Generic;
using System.Text;
using Visus.Cuid;

namespace FitLog.Domain.Entities
{
    public class Comment
    {
        public string Id { get; set; } = new Cuid2().ToString();
        public string UserId { get; set; } = string.Empty;
        public User User { get; set; } = null!;

        public string WorkoutId { get; set; } = string.Empty;
        public Workout Workout { get; set; } = null!;

        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsEdited { get; set; } = false;
        public DateTime? EditedAt { get; set; }
        public string? ParentCommentId { get; set; }
    }
}
