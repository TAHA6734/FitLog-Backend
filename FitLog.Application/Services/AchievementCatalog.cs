using FitLog.Domain.Enums;

namespace FitLog.Application.Services;

public enum AchievementTier
{
    Beginner,
    Amateur,
    Pro,
    SuperAthlete
}

public class AchievementDefinition
{
    public string Key { get; set; } = string.Empty;
    public WorkoutType Sport { get; set; }
    public AchievementTier Tier { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Threshold { get; set; }
    public string Unit { get; set; } = string.Empty;
}

public static class AchievementCatalog
{
    public static readonly List<AchievementDefinition> All = new()
{
// Koşu (Running)
new() { Key = "run_beginner", Sport = WorkoutType.Running, Tier = AchievementTier.Beginner, Title = "İlk Adımlar", Description = "Toplamda 10 km koş", Threshold = 10, Unit = "km" },
new() { Key = "run_amateur", Sport = WorkoutType.Running, Tier = AchievementTier.Amateur, Title = "Yol Avcısı", Description = "Toplamda 50 km koş", Threshold = 50, Unit = "km" },
new() { Key = "run_pro", Sport = WorkoutType.Running, Tier = AchievementTier.Pro, Title = "Rüzgar Gibi", Description = "Toplamda 200 km koş", Threshold = 200, Unit = "km" },
new() { Key = "run_super", Sport = WorkoutType.Running, Tier = AchievementTier.SuperAthlete, Title = "Efsanevi Koşucu", Description = "Toplamda 500 km koş", Threshold = 500, Unit = "km" },

// Yüzme (Swimming)
new() { Key = "swim_beginner", Sport = WorkoutType.Swimming, Tier = AchievementTier.Beginner, Title = "Suya Alışma", Description = "Toplamda 500 m yüz", Threshold = 500, Unit = "m" },
new() { Key = "swim_amateur", Sport = WorkoutType.Swimming, Tier = AchievementTier.Amateur, Title = "Dalga Kıran", Description = "Toplamda 3.000 m yüz", Threshold = 3000, Unit = "m" },
new() { Key = "swim_pro", Sport = WorkoutType.Swimming, Tier = AchievementTier.Pro, Title = "Derin Sular", Description = "Toplamda 15.000 m yüz", Threshold = 15000, Unit = "m" },
new() { Key = "swim_super", Sport = WorkoutType.Swimming, Tier = AchievementTier.SuperAthlete, Title = "Okyanus Efendisi", Description = "Toplamda 50.000 m yüz", Threshold = 50000, Unit = "m" },

// Ağırlık (Weightlifting)
new() { Key = "lift_beginner", Sport = WorkoutType.Weightlifting, Tier = AchievementTier.Beginner, Title = "İlk Set", Description = "Tek seferde 20 kg kaldır", Threshold = 20, Unit = "kg" },
new() { Key = "lift_amateur", Sport = WorkoutType.Weightlifting, Tier = AchievementTier.Amateur, Title = "Demir Bilek", Description = "Tek seferde 60 kg kaldır", Threshold = 60, Unit = "kg" },
new() { Key = "lift_pro", Sport = WorkoutType.Weightlifting, Tier = AchievementTier.Pro, Title = "Güç Canavarı", Description = "Tek seferde 140 kg kaldır", Threshold = 140, Unit = "kg" },
new() { Key = "lift_super", Sport = WorkoutType.Weightlifting, Tier = AchievementTier.SuperAthlete, Title = "Boğa Gücü", Description = "Tek seferde 300 kg kaldır", Threshold = 300, Unit = "kg" },

// Yoga
new() { Key = "yoga_beginner", Sport = WorkoutType.Yoga, Tier = AchievementTier.Beginner, Title = "Nefes Al", Description = "Toplamda 60 dk yoga yap", Threshold = 60, Unit = "dk" },
new() { Key = "yoga_amateur", Sport = WorkoutType.Yoga, Tier = AchievementTier.Amateur, Title = "Denge Ustası", Description = "Toplamda 300 dk yoga yap", Threshold = 300, Unit = "dk" },
new() { Key = "yoga_pro", Sport = WorkoutType.Yoga, Tier = AchievementTier.Pro, Title = "İç Huzur", Description = "Toplamda 1.000 dk yoga yap", Threshold = 1000, Unit = "dk" },
new() { Key = "yoga_super", Sport = WorkoutType.Yoga, Tier = AchievementTier.SuperAthlete, Title = "Aydınlanma", Description = "Toplamda 3.000 dk yoga yap", Threshold = 3000, Unit = "dk" },
};
}






