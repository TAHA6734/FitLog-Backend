using System;
using System.Collections.Generic;
using System.Text;
using Visus.Cuid;

namespace FitLog.Domain.Entities
{
    public class Tag
    {
        public string Id { get; set; } = new Cuid2().ToString();
        public string Name { get; set; } = string.Empty;

        public ICollection<WorkoutTag> WorkoutTags { get; set; }  = new List<WorkoutTag>();
    }
}
