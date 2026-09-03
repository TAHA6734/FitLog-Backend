using System;
using System.Collections.Generic;
using System.Text;

namespace FitLog.Domain.Entities
{
    public class WorkoutTag
    {
        public string WorkoutId { get; set; }   = string.Empty;
        public Workout Workout { get; set; } = null!;

        public string TagId { get; set; } = string.Empty;
        public Tag Tag { get; set; } = null!;
    }
}
