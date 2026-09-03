using System;
using System.Collections.Generic;
using System.Text;

namespace FitLog.Application.Interfaces;

public interface ILikeService
{
    Task LikeWorkoutAsync(string userId, string workoutId);
    Task UnlikeWorkoutAsync(string userId, string workoutId);
}
