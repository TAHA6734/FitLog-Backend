using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace FitLog.Application.DTOs.User;

public class WeeklySummaryDto
{
    public int TotalWorkouts { get; set; }
    public double TotalDistance { get; set; }
    public TimeSpan TotalDuration { get; set; }
    public int CurrentStreak { get; set; }
    public DateTime WeekStart { get; set; }
    public DateTime WeekEnd { get; set; }
}
