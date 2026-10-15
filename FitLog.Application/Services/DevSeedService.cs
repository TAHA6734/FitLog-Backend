using FitLog.Application.DTOs.DevSeed;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Enums;
using FitLog.Domain.Interfaces;
using Org.BouncyCastle.Crypto.Generators;

namespace FitLog.Application.Services;

public class DevSeedService : IDevSeedService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly Random _rng = new();

    private const string SeedPrefix = "demo_";
    private const string SeedPassword = "Demo1234!";

    private static readonly string[] FirstNames = {
"Ayşe","Mehmet","Zeynep","Ali","Elif","Ahmet","Merve","Emre","Burcu","Can",
"Deniz","Ece","Furkan","Gizem","Hakan","Irem","Kaan","Leyla","Murat","Nazlı",
"Onur","Pelin","Serkan","Tuğçe","Uğur","Yasemin","Berk","Ceyda","Doğa","Eren"
};
    private static readonly string[] LastNames = {
"Yılmaz","Kaya","Demir","Şahin","Çelik","Yıldız","Aydın","Öztürk","Arslan","Doğan",
"Kılıç","Aslan","Çetin","Kara","Koç","Kurt","Özkan","Şimşek","Polat","Aksoy"
};
    private static readonly string[] Cities = {
"İstanbul","Ankara","İzmir","Bursa","Antalya","Adana","Konya","Gaziantep","Kayseri","Eskişehir","Trabzon","Mersin"
};
    private static readonly string[] Bios = {
"Her gün biraz daha iyi 💪","Koşu tutkunu 🏃","Disiplin özgürlüktür.","Bugün de bir adım daha.",
"Sağlıklı yaşam, mutlu yaşam.","Vazgeçmek yok.","Kendi rekorlarımı kırıyorum.","Antrenman bir yaşam biçimi.",
"Yoga ile iç huzur 🧘","Demir kaldırmak terapidir.","Yüzme benim tutkum 🏊","Her antrenman bir zafer.",
""
};
    private static readonly string[] GroupNames = {
"Sabah Koşucuları","Demir Kulübü","Yüzme Takımı","Yoga ve Nefes","Bisiklet Tutkunları","Haftasonu Sporcuları"
};
    private static readonly string[] GroupDescriptions = {
"Birlikte daha güçlüyüz.","Her seviyeden sporcuya açık.","Hedeflerimize birlikte koşuyoruz.",
"Motivasyon ve dostluk bir arada.","Antrenman planlarını burada paylaşıyoruz."
};
    private static readonly string[] RunningDescriptions = { "Sabah koşusu harikaydı", "Bugün tempo çalıştım", "Uzun koşu günü", "Parkurda yeni rekor", "Yağmurda koşmak apayrı bir keyif" };
    private static readonly string[] LiftingDescriptions = { "Bugün bacak günü", "Yeni PR kırdım!", "Göğüs-triceps antrenmanı", "Sırt günü, çok yorucuydu", "Ağırlık salonunda güzel bir gündü" };
    private static readonly string[] SwimmingDescriptions = { "Havuzda serbest stil çalıştım", "Bugün kulaç sayımı arttırdım", "Yüzme antrenmanı bitirdim", "Sırtüstü teknik çalışması" };
    private static readonly string[] YogaDescriptions = { "Sabah yoga rutinim", "Nefes ve denge çalışması", "Bugün esneklik günüydü", "Meditasyon ile bitirdim" };
    private static readonly string[] CyclingDescriptions = { "Bisiklet turu harikaydı", "Şehir turu tamamlandı", "Tepe tırmanışı zorluydu" };
    private static readonly string[] Comments = {
"Harika olmuş! 👏","Devam et böyle!","Süpersin 💪","Bu tempo çok iyi","İlham verici!","Ben de katılmak isterim",
"Rekorunu geçtin mi?","Aynen böyle devam!","Çok motive edici","Bugün ben de yaptım"
};
    private static readonly string[] StoryTexts = { "Bugün harika bir gündü! 🔥", "Hedefe bir adım daha", "Antrenman zamanı 💪", "", "" };
    private static readonly string[] CoverThemes = { "sunset", "ocean", "royal", "emerald-gold", "midnight" };
    private const string SampleVideoUrl = "https://res.cloudinary.com/demo/video/upload/dog.mp4";
    public DevSeedService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<SeedResultDto> SeedAsync(string? targetUsername)
    {
        var existing = await _unitOfWork.Users.GetAllAsync();
        if (existing.Any(u => u.Username.StartsWith(SeedPrefix)))
        {
            return new SeedResultDto
            {
                Success = false,
                Message = "Demo verisi zaten mevcut. Önce /api/DevSeed/clear ile temizle."
            };
        }

        var counts = new Dictionary<string, int>();

        var users = await CreateUsersAsync(55);
        counts["Kullanıcılar"] = users.Count;

        await CreateFollowGraphAsync(users);
        counts["Takip İlişkileri"] = users.Count * 8; // yaklaşık

        var workouts = await CreateWorkoutsAsync(users);
        counts["Antrenmanlar"] = workouts.Count;

        // Haftalık Gelişim ve İstikrar Skoru (AHP+TOPSIS) kriterlerinin anlamlı ve
        // birbirinden farklı değerlerle dolu görünmesi için, kullanıcıların bir
        // kısmına bilinçli olarak "bu hafta" ve "geçen hafta" antrenmanları ekliyoruz.
        var scoreDemoWorkouts = await EnsureRecentActivityForScoreDemoAsync(users);
        workouts.AddRange(scoreDemoWorkouts);
        counts["Gelişim Skoru İçin Güncel Antrenman"] = scoreDemoWorkouts.Count;

        var (likeCount, commentCount) = await CreateLikesAndCommentsAsync(users, workouts);
        counts["Beğeniler"] = likeCount;
        counts["Yorumlar"] = commentCount;

        var groupCount = await CreateGroupsAsync(users);
        counts["Gruplar"] = groupCount;

        var (repostCount, templateCount, savedCount) = await CreateExtrasAsync(users, workouts);
        counts["Repostlar"] = repostCount;
        counts["Şablonlar"] = templateCount;
        counts["Kaydedilenler"] = savedCount;

        var messageCount = await CreateConversationsAsync(users);
        counts["Mesajlar"] = messageCount;

        var storyCount = await CreateStoriesAsync(users);
        counts["Hikayeler"] = storyCount;

        var notifCount = await CreateBlockPairAsync(users);
        counts["Engelleme Örneği"] = notifCount;

        var targetConnected = 0;
        var partnersEnsured = 0;
        if (!string.IsNullOrWhiteSpace(targetUsername))
        {
            var allUsers = await _unitOfWork.Users.GetAllAsync();
            var target = allUsers.FirstOrDefault(u => u.Username.Equals(targetUsername, StringComparison.OrdinalIgnoreCase));
            if (target != null)
            {
                targetConnected = await ConnectToTargetAsync(target, users);
                partnersEnsured = await EnsureWorkoutPartnersForTargetAsync(target, users);
            }
        }
        counts["Hedef Hesaba Bağlanan"] = targetConnected;
        counts["Antrenman Ortağı Eşleşmeleri"] = partnersEnsured;



        return new SeedResultDto
        {
            Success = true,
            Message = $"Demo verisi başarıyla oluşturuldu. Tüm demo hesapların şifresi: {SeedPassword}",
            Counts = counts
        };
    }

    // ---------------------------------------------------------------
    // KULLANICILAR
    // ---------------------------------------------------------------
    private async Task<List<User>> CreateUsersAsync(int count)
    {
        var users = new List<User>();
        var usedUsernames = new HashSet<string>();

        for (int i = 0; i < count; i++)
        {
            var first = FirstNames[_rng.Next(FirstNames.Length)];
            var last = LastNames[_rng.Next(LastNames.Length)];
            var baseUsername = $"{SeedPrefix}{Normalize(first)}_{Normalize(last)}";
            var username = baseUsername;
            int suffix = 1;
            while (usedUsernames.Contains(username))
            {
                username = $"{baseUsername}{suffix}";
                suffix++;
            }
            usedUsernames.Add(username);

            var isPremium = _rng.NextDouble() < 0.12;
            var isPrivate = _rng.NextDouble() < 0.15;
            var isElite = _rng.NextDouble() < 0.18;

            var preferredTypes = new List<int>();
            var typeChoices = new[] { 0, 1, 2, 3, 4, 5 };
            var typeCount = _rng.Next(1, 4);
            foreach (var t in typeChoices.OrderBy(_ => _rng.Next()).Take(typeCount))
                preferredTypes.Add(t);

            var user = new User
            {
                Username = username,
                Email = $"{username}@fitlogdemo.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(SeedPassword),
                Bio = Bios[_rng.Next(Bios.Length)],
                ProfilePhotoUrl = $"https://i.pravatar.cc/300?img={_rng.Next(1, 70)}",
                CoverPhotoUrl = isPremium ? $"gradient:{CoverThemes[_rng.Next(CoverThemes.Length)]}" : null,
                City = Cities[_rng.Next(Cities.Length)],
                IsPrivate = isPrivate,
                ShowOnLeaderboard = true,
                HasCompletedOnboarding = true,
                PreferredWorkoutTypes = string.Join(",", preferredTypes),
                FitnessGoal = "Formda kalmak",
                StatsVisibility = StatsVisibility.Public,
                IsPremium = isPremium,
                PremiumSince = isPremium ? DateTime.UtcNow.AddDays(-_rng.Next(1, 20)) : null,
                PremiumExpiresAt = isPremium ? DateTime.UtcNow.AddDays(_rng.Next(5, 25)) : null,
                CurrentStreak = _rng.Next(0, 15),
                LongestStreak = _rng.Next(5, 40),
                LastWorkoutDate = DateTime.UtcNow.AddDays(-_rng.Next(0, 3))
            };

            await _unitOfWork.Users.AddAsync(user);
            users.Add(user);
        }

        await _unitOfWork.SaveChangesAsync();
        return users;
    }

    private static string Normalize(string input)
    {
        var map = new Dictionary<char, char> { { 'ı', 'i' }, { 'İ', 'i' }, { 'ş', 's' }, { 'Ş', 's' }, { 'ğ', 'g' }, { 'Ğ', 'g' }, { 'ü', 'u' }, { 'Ü', 'u' }, { 'ö', 'o' }, { 'Ö', 'o' }, { 'ç', 'c' }, { 'Ç', 'c' } };
        var chars = input.ToLowerInvariant().Select(c => map.TryGetValue(c, out var r) ? r : c);
        return new string(chars.ToArray());
    }

    // ---------------------------------------------------------------
    // TAKİP AĞI
    // ---------------------------------------------------------------
    private async Task CreateFollowGraphAsync(List<User> users)
    {
        foreach (var user in users)
        {
            var followCount = _rng.Next(5, 16);
            var candidates = users.Where(u => u.Id != user.Id).OrderBy(_ => _rng.Next()).Take(followCount);

            foreach (var target in candidates)
            {
                var isAccepted = !target.IsPrivate || _rng.NextDouble() < 0.7;
                var follow = new Follow
                {
                    FollowerId = user.Id,
                    FollowingId = target.Id,
                    IsAccepted = isAccepted
                };
                await _unitOfWork.Follows.AddAsync(follow);

                if (isAccepted)
                {
                    await _unitOfWork.Notifications.AddAsync(new Notification
                    {
                        UserId = target.Id,
                        Type = "follow",
                        Message = $"{user.Username} seni takip etmeye başladı",
                        RelatedUserId = user.Id,
                        IsRead = _rng.NextDouble() < 0.5,
                        CreatedAt = DateTime.UtcNow.AddHours(-_rng.Next(1, 72))
                    });
                }
                else
                {
                    await _unitOfWork.Notifications.AddAsync(new Notification
                    {
                        UserId = target.Id,
                        Type = "follow_request",
                        Message = $"{user.Username} seni takip etmek istiyor",
                        RelatedUserId = user.Id,
                        IsRead = false,
                        CreatedAt = DateTime.UtcNow.AddHours(-_rng.Next(1, 48))
                    });
                }
            }
        }
        await _unitOfWork.SaveChangesAsync();
    }

    // ---------------------------------------------------------------
    // ANTRENMANLAR
    // ---------------------------------------------------------------
    private async Task<List<Workout>> CreateWorkoutsAsync(List<User> users)
    {
        var workouts = new List<Workout>();

        foreach (var user in users)
        {
            var isElite = _rng.NextDouble() < 0.18;
            var workoutCount = isElite ? _rng.Next(12, 20) : _rng.Next(3, 10);

            for (int i = 0; i < workoutCount; i++)
            {
                var type = (WorkoutType)_rng.Next(0, 6);
                var createdAt = DateTime.UtcNow.AddDays(-_rng.Next(0, 30)).AddHours(-_rng.Next(0, 23));

                var workout = new Workout
                {
                    UserId = user.Id,
                    Type = type,
                    CreatedAt = createdAt
                };

                switch (type)
                {
                    case WorkoutType.Running:
                        workout.Description = RunningDescriptions[_rng.Next(RunningDescriptions.Length)];
                        workout.Distance = Math.Round(isElite ? _rng.Next(15, 45) + _rng.NextDouble() : _rng.Next(3, 12) + _rng.NextDouble(), 1);
                        workout.Duration = TimeSpan.FromMinutes(_rng.Next(20, 90));
                        if (_rng.NextDouble() < 0.25)
                        {
                            var (route, elevationGain) = BuildFakeRouteWithElevation();
                            workout.RouteCoordinates = route;
                            workout.ElevationGainMeters = elevationGain;
                        }
                        break;
                    case WorkoutType.Weightlifting:
                        workout.Description = LiftingDescriptions[_rng.Next(LiftingDescriptions.Length)];
                        workout.WeightKg = Math.Round((double)(isElite ? _rng.Next(120, 310) : _rng.Next(20, 100)), 1); workout.Reps = _rng.Next(4, 15);
                        workout.Sets = _rng.Next(3, 6);
                        break;
                    case WorkoutType.Swimming:
                        workout.Description = SwimmingDescriptions[_rng.Next(SwimmingDescriptions.Length)];
                        workout.DistanceMeters = isElite ? _rng.Next(3000, 6500) : _rng.Next(300, 2000);
                        workout.Duration = TimeSpan.FromMinutes(_rng.Next(20, 70));
                        break;
                    case WorkoutType.Cycling:
                        workout.Description = CyclingDescriptions[_rng.Next(CyclingDescriptions.Length)];
                        workout.Distance = Math.Round(_rng.Next(10, 60) + _rng.NextDouble(), 1);
                        workout.Duration = TimeSpan.FromMinutes(_rng.Next(30, 120));
                        break;
                    case WorkoutType.Yoga:
                        workout.Description = YogaDescriptions[_rng.Next(YogaDescriptions.Length)];
                        workout.Duration = TimeSpan.FromMinutes(isElite ? _rng.Next(60, 120) : _rng.Next(20, 55));
                        workout.FocusArea = new[] { "Esneklik", "Güç", "Denge", "Nefes / Meditasyon", "Genel" }[_rng.Next(5)];
                        break;
                    default:
                        workout.Description = "Bugün farklı bir antrenman yaptım";
                        workout.CustomStat = $"{_rng.Next(10, 60)} dakika aktivite";
                        break;
                }

                if (_rng.NextDouble() < 0.55)
                {
                    workout.PhotoUrl = $"https://picsum.photos/seed/{user.Username}{i}/800/600";
                }
                else if (_rng.NextDouble() < 0.08)
                {
                    workout.VideoUrl = SampleVideoUrl;
                }

                await _unitOfWork.Workouts.AddAsync(workout);
                workouts.Add(workout);
            }
        }

        await _unitOfWork.SaveChangesAsync();
        return workouts;
    }

    // ---------------------------------------------------------------
    // GELİŞİM SKORU (AHP+TOPSIS) İÇİN GÜNCEL AKTİVİTE
    // ---------------------------------------------------------------
    // Yukarıdaki CreateWorkoutsAsync, antrenmanları son 30 güne rastgele dağıtır;
    // bu dağılım "bu hafta" / "geçen hafta" kıyaslamasını anlamlı kılacak şekilde
    // kontrollü değildir. Bu metod, Liderlik Tablosu'ndaki "Gelişim Skoru" sekmesinin
    // gerçekten dolu ve birbirinden farklı değerlerle görünmesi için, seçili
    // kullanıcılara bilinçli olarak son 7 gün + önceki 7 gün için antrenman ekler;
    // her kullanıcıya rastgele bir eğilim (hızlanıyor / yavaşlıyor / sabit) atanır.
    private async Task<List<Workout>> EnsureRecentActivityForScoreDemoAsync(List<User> users)
    {
        var newWorkouts = new List<Workout>();
        var today = DateTime.UtcNow.Date;
        var demoCandidates = users.OrderBy(_ => _rng.Next()).Take(28).ToList();

        foreach (var user in demoCandidates)
        {
            var trend = _rng.NextDouble();
            bool isImproving = trend < 0.4;
            bool isDeclining = !isImproving && trend < 0.8;
            double basePaceMinPerKm = 5.0 + _rng.NextDouble() * 3.0;

            // --- BU HAFTA (son 0-6 gün) ---
            var activeDaysThisWeek = _rng.Next(2, 6);
            var usedDaysThisWeek = Enumerable.Range(0, 7).OrderBy(_ => _rng.Next()).Take(activeDaysThisWeek).ToList();

            foreach (var dayOffset in usedDaysThisWeek)
            {
                var createdAt = today.AddDays(-dayOffset).AddHours(_rng.Next(6, 21));
                var useCardio = _rng.NextDouble() < 0.75;

                if (useCardio)
                {
                    var isCycling = _rng.NextDouble() < 0.3;
                    var distance = Math.Round(3 + _rng.NextDouble() * 12, 1);
                    var pace = isImproving ? basePaceMinPerKm - 0.3 - _rng.NextDouble() * 0.5
                             : isDeclining ? basePaceMinPerKm + 0.3 + _rng.NextDouble() * 0.5
                             : basePaceMinPerKm + (_rng.NextDouble() - 0.5) * 0.1;
                    pace = Math.Max(3.0, pace);

                    var workout = new Workout
                    {
                        UserId = user.Id,
                        Type = isCycling ? WorkoutType.Cycling : WorkoutType.Running,
                        Description = isCycling
                            ? CyclingDescriptions[_rng.Next(CyclingDescriptions.Length)]
                            : RunningDescriptions[_rng.Next(RunningDescriptions.Length)],
                        Distance = distance,
                        Duration = TimeSpan.FromMinutes(pace * distance),
                        CreatedAt = createdAt
                    };

                    if (_rng.NextDouble() < 0.35)
                    {
                        var (route, elevationGain) = BuildFakeRouteWithElevation();
                        workout.RouteCoordinates = route;
                        workout.ElevationGainMeters = elevationGain;
                    }

                    if (_rng.NextDouble() < 0.5)
                        workout.PhotoUrl = $"https://picsum.photos/seed/{user.Username}score{dayOffset}/800/600";

                    await _unitOfWork.Workouts.AddAsync(workout);
                    newWorkouts.Add(workout);
                }
                else
                {
                    // branş çeşitliliği kriterini (C5) beslemek için ara sıra farklı bir spor dalı
                    var type = new[] { WorkoutType.Weightlifting, WorkoutType.Swimming, WorkoutType.Yoga }[_rng.Next(3)];
                    var workout = new Workout
                    {
                        UserId = user.Id,
                        Type = type,
                        CreatedAt = createdAt
                    };

                    switch (type)
                    {
                        case WorkoutType.Weightlifting:
                            workout.Description = LiftingDescriptions[_rng.Next(LiftingDescriptions.Length)];
                            workout.WeightKg = Math.Round((double)_rng.Next(30, 100), 1);
                            workout.Reps = _rng.Next(4, 15);
                            workout.Sets = _rng.Next(3, 6);
                            break;
                        case WorkoutType.Swimming:
                            workout.Description = SwimmingDescriptions[_rng.Next(SwimmingDescriptions.Length)];
                            workout.DistanceMeters = _rng.Next(500, 2500);
                            workout.Duration = TimeSpan.FromMinutes(_rng.Next(20, 60));
                            break;
                        default:
                            workout.Description = YogaDescriptions[_rng.Next(YogaDescriptions.Length)];
                            workout.Duration = TimeSpan.FromMinutes(_rng.Next(20, 55));
                            workout.FocusArea = new[] { "Esneklik", "Güç", "Denge", "Nefes / Meditasyon", "Genel" }[_rng.Next(5)];
                            break;
                    }

                    await _unitOfWork.Workouts.AddAsync(workout);
                    newWorkouts.Add(workout);
                }
            }

            // --- GEÇEN HAFTA (7-13 gün önce) — tempo kıyaslaması (C3) için referans ---
            var activeDaysLastWeek = _rng.Next(1, 4);
            var usedDaysLastWeek = Enumerable.Range(7, 7).OrderBy(_ => _rng.Next()).Take(activeDaysLastWeek).ToList();

            foreach (var dayOffset in usedDaysLastWeek)
            {
                var createdAt = today.AddDays(-dayOffset).AddHours(_rng.Next(6, 21));
                var isCycling = _rng.NextDouble() < 0.3;
                var distance = Math.Round(3 + _rng.NextDouble() * 12, 1);
                var pace = Math.Max(3.0, basePaceMinPerKm + (_rng.NextDouble() - 0.5) * 0.3);

                var workout = new Workout
                {
                    UserId = user.Id,
                    Type = isCycling ? WorkoutType.Cycling : WorkoutType.Running,
                    Description = isCycling
                        ? CyclingDescriptions[_rng.Next(CyclingDescriptions.Length)]
                        : RunningDescriptions[_rng.Next(RunningDescriptions.Length)],
                    Distance = distance,
                    Duration = TimeSpan.FromMinutes(pace * distance),
                    CreatedAt = createdAt
                };

                await _unitOfWork.Workouts.AddAsync(workout);
                newWorkouts.Add(workout);
            }
        }

        await _unitOfWork.SaveChangesAsync();
        return newWorkouts;
    }

    // Enlem/boylam ile birlikte yükseklik (irtifa) verisi de taşıyan sahte bir GPX
    // rotası üretir; ardışık noktalar arasındaki pozitif yükseklik farkları toplanarak
    // gerçekçi bir kümülatif tırmanış (ElevationGainMeters) değeri hesaplanır.
    private (string route, double elevationGain) BuildFakeRouteWithElevation()
    {
        double baseLat = 41.0 + _rng.NextDouble() * 0.05;
        double baseLng = 28.9 + _rng.NextDouble() * 0.05;
        double elevation = 50 + _rng.NextDouble() * 100;
        double totalGain = 0;

        var points = new List<string>();
        for (int i = 0; i < 10; i++)
        {
            var lat = baseLat + (i * 0.002) + (_rng.NextDouble() * 0.001);
            var lng = baseLng + (i * 0.002) + (_rng.NextDouble() * 0.001);

            var elevationDelta = (_rng.NextDouble() - 0.35) * 8;
            elevation = Math.Max(0, elevation + elevationDelta);
            if (elevationDelta > 1.0) totalGain += elevationDelta;

            points.Add($"{{\"Lat\":{lat.ToString(System.Globalization.CultureInfo.InvariantCulture)},\"Lng\":{lng.ToString(System.Globalization.CultureInfo.InvariantCulture)},\"Elevation\":{elevation.ToString("F1", System.Globalization.CultureInfo.InvariantCulture)}}}");
        }

        var route = "[" + string.Join(",", points) + "]";
        return (route, Math.Round(totalGain, 1));
    }

    // ---------------------------------------------------------------
    // BEĞENİ + YORUM
    // ---------------------------------------------------------------
    private async Task<(int likes, int comments)> CreateLikesAndCommentsAsync(List<User> users, List<Workout> workouts)
    {
        int likeCount = 0, commentCount = 0;

        foreach (var workout in workouts)
        {
            var potentialActors = users.Where(u => u.Id != workout.UserId).OrderBy(_ => _rng.Next()).Take(_rng.Next(0, 12));

            foreach (var actor in potentialActors)
            {
                if (_rng.NextDouble() < 0.6)
                {
                    await _unitOfWork.Likes.AddAsync(new Like { UserId = actor.Id, WorkoutId = workout.Id });
                    likeCount++;

                    await _unitOfWork.Notifications.AddAsync(new Notification
                    {
                        UserId = workout.UserId,
                        Type = "like",
                        Message = $"{actor.Username} antrenmanını beğendi",
                        WorkoutId = workout.Id,
                        RelatedUserId = actor.Id,
                        IsRead = _rng.NextDouble() < 0.4,
                        CreatedAt = workout.CreatedAt.AddHours(_rng.Next(1, 48))
                    });
                }

                if (_rng.NextDouble() < 0.25)
                {
                    var content = Comments[_rng.Next(Comments.Length)];
                    await _unitOfWork.Comments.AddAsync(new Comment
                    {
                        UserId = actor.Id,
                        WorkoutId = workout.Id,
                        Content = content,
                        CreatedAt = workout.CreatedAt.AddHours(_rng.Next(1, 60))
                    });
                    commentCount++;

                    await _unitOfWork.Notifications.AddAsync(new Notification
                    {
                        UserId = workout.UserId,
                        Type = "comment",
                        Message = $"{actor.Username} yorum yaptı: {content}",
                        WorkoutId = workout.Id,
                        RelatedUserId = actor.Id,
                        IsRead = _rng.NextDouble() < 0.4,
                        CreatedAt = workout.CreatedAt.AddHours(_rng.Next(1, 60))
                    });
                }
            }
        }

        await _unitOfWork.SaveChangesAsync();
        return (likeCount, commentCount);
    }

    // ---------------------------------------------------------------
    // GRUPLAR
    // ---------------------------------------------------------------
    private async Task<int> CreateGroupsAsync(List<User> users)
    {
        int count = 0;
        for (int i = 0; i < GroupNames.Length; i++)
        {
            var founder = users[_rng.Next(users.Count)];
            var group = new Group
            {
                Name = GroupNames[i],
                Description = GroupDescriptions[_rng.Next(GroupDescriptions.Length)],
                CreatedByUserId = founder.Id
            };
            await _unitOfWork.Groups.AddAsync(group);
            await _unitOfWork.SaveChangesAsync();

            await _unitOfWork.GroupMembers.AddAsync(new GroupMember
            {
                GroupId = group.Id,
                UserId = founder.Id,
                Role = GroupRole.Admin
            });

            var members = users.Where(u => u.Id != founder.Id).OrderBy(_ => _rng.Next()).Take(_rng.Next(8, 20));
            foreach (var m in members)
            {
                await _unitOfWork.GroupMembers.AddAsync(new GroupMember
                {
                    GroupId = group.Id,
                    UserId = m.Id,
                    Role = GroupRole.Member
                });
            }
            count++;
        }
        await _unitOfWork.SaveChangesAsync();
        return count;
    }

    // ---------------------------------------------------------------
    // REPOST / ŞABLON / KAYDEDİLEN
    // ---------------------------------------------------------------
    private async Task<(int reposts, int templates, int saved)> CreateExtrasAsync(List<User> users, List<Workout> workouts)
    {
        int repostCount = 0, templateCount = 0, savedCount = 0;

        foreach (var user in users)
        {
            if (_rng.NextDouble() < 0.4)
            {
                var candidate = workouts.Where(w => w.UserId != user.Id).OrderBy(_ => _rng.Next()).FirstOrDefault();
                if (candidate != null)
                {
                    await _unitOfWork.Reposts.AddAsync(new Repost
                    {
                        UserId = user.Id,
                        WorkoutId = candidate.Id,
                        Note = _rng.NextDouble() < 0.6 ? "Bu harikaydı, paylaşmadan duramadım!" : null,
                        CreatedAt = DateTime.UtcNow.AddHours(-_rng.Next(1, 100))
                    });
                    repostCount++;
                }
            }

            if (_rng.NextDouble() < 0.5)
            {
                var templateType = (WorkoutType)_rng.Next(0, 5);
                await _unitOfWork.WorkoutTemplates.AddAsync(new WorkoutTemplate
                {
                    UserId = user.Id,
                    Name = $"{templateType} Rutinim",
                    Type = templateType,
                    Description = "Sık kullandığım antrenman şablonu",
                    Duration = TimeSpan.FromMinutes(_rng.Next(20, 60))
                });
                templateCount++;
            }

            var savedCandidates = workouts.Where(w => w.UserId != user.Id).OrderBy(_ => _rng.Next()).Take(_rng.Next(0, 4));
            foreach (var w in savedCandidates)
            {
                await _unitOfWork.SavedWorkouts.AddAsync(new SavedWorkout { UserId = user.Id, WorkoutId = w.Id });
                savedCount++;
            }
        }

        await _unitOfWork.SaveChangesAsync();
        return (repostCount, templateCount, savedCount);
    }

    // ---------------------------------------------------------------
    // SOHBETLER
    // ---------------------------------------------------------------
    private async Task<int> CreateConversationsAsync(List<User> users)
    {
        int messageCount = 0;
        var pairsUsed = new HashSet<string>();
        var conversationCandidates = users.OrderBy(_ => _rng.Next()).Take(30).ToList();

        for (int i = 0; i < conversationCandidates.Count - 1; i += 2)
        {
            var userA = conversationCandidates[i];
            var userB = conversationCandidates[i + 1];
            var pairKey = string.CompareOrdinal(userA.Id, userB.Id) < 0 ? $"{userA.Id}-{userB.Id}" : $"{userB.Id}-{userA.Id}";
            if (!pairsUsed.Add(pairKey)) continue;

            var isPending = _rng.NextDouble() < 0.15;

            var conversation = new Conversation
            {
                UserOneId = userA.Id,
                UserTwoId = userB.Id,
                IsAccepted = !isPending,
                InitiatorId = isPending ? userA.Id : null
            };
            await _unitOfWork.Conversations.AddAsync(conversation);
            await _unitOfWork.SaveChangesAsync();

            var msgCount = isPending ? 1 : _rng.Next(3, 9);
            var lastAt = DateTime.UtcNow.AddDays(-_rng.Next(0, 5));

            for (int m = 0; m < msgCount; m++)
            {
                var sender = m % 2 == 0 ? userA : userB;
                lastAt = lastAt.AddMinutes(_rng.Next(5, 200));
                var isRead = m < msgCount - 1 && _rng.NextDouble() < 0.7;

                var message = new Message
                {
                    ConversationId = conversation.Id,
                    SenderId = sender.Id,
                    Content = Comments[_rng.Next(Comments.Length)],
                    IsRead = isRead,
                    IsDelivered = true,
                    DeliveredAt = lastAt,
                    ReadAt = isRead ? lastAt.AddMinutes(2) : null,
                    CreatedAt = lastAt
                };
                await _unitOfWork.Messages.AddAsync(message);
                messageCount++;
            }

            conversation.LastMessageAt = lastAt;
            _unitOfWork.Conversations.Update(conversation);

            if (!isPending && _rng.NextDouble() < 0.15)
            {
                await _unitOfWork.PinnedConversations.AddAsync(new PinnedConversation
                {
                    UserId = userA.Id,
                    ConversationId = conversation.Id
                });
            }
        }

        await _unitOfWork.SaveChangesAsync();
        return messageCount;
    }

    // ---------------------------------------------------------------
    // HİKAYELER
    // ---------------------------------------------------------------
    private async Task<int> CreateStoriesAsync(List<User> users)
    {
        int storyCount = 0;
        var storyAuthors = users.OrderBy(_ => _rng.Next()).Take(25).ToList();
        var allFollows = await _unitOfWork.Follows.GetAllAsync();

        foreach (var author in storyAuthors)
        {
            var count = _rng.Next(1, 3);
            for (int i = 0; i < count; i++)
            {
                var createdAt = DateTime.UtcNow.AddHours(-_rng.Next(0, 18));
                var durationOptions = new[] { 5, 10, 15 };
                var hasText = _rng.NextDouble() < 0.4;
                var text = hasText ? StoryTexts[_rng.Next(StoryTexts.Length)] : null;

                var story = new Story
                {
                    UserId = author.Id,
                    MediaUrl = $"https://picsum.photos/seed/story{author.Username}{i}/720/1280",
                    MediaType = "image",
                    DurationSeconds = durationOptions[_rng.Next(durationOptions.Length)],
                    TextContent = string.IsNullOrEmpty(text) ? null : text,
                    TextFontFamily = string.IsNullOrEmpty(text) ? null : "sans",
                    TextFontSize = string.IsNullOrEmpty(text) ? null : 28,
                    TextColor = string.IsNullOrEmpty(text) ? null : "#ffffff",
                    TextPositionXPercent = string.IsNullOrEmpty(text) ? null : 50,
                    TextPositionYPercent = string.IsNullOrEmpty(text) ? null : 50,
                    CreatedAt = createdAt,
                    ExpiresAt = createdAt.AddHours(24)
                };
                await _unitOfWork.Stories.AddAsync(story);
                await _unitOfWork.SaveChangesAsync();
                storyCount++;

                var viewers = allFollows
                .Where(f => f.FollowingId == author.Id && f.IsAccepted)
                .Select(f => f.FollowerId)
                .Distinct()
                .OrderBy(_ => _rng.Next())
                .Take(_rng.Next(0, 8));

                foreach (var viewerId in viewers)
                {
                    await _unitOfWork.StoryViews.AddAsync(new StoryView
                    {
                        StoryId = story.Id,
                        ViewerId = viewerId,
                        ViewedAt = createdAt.AddMinutes(_rng.Next(5, 500))
                    });
                }
            }
        }

        await _unitOfWork.SaveChangesAsync();
        return storyCount;
    }

    // ---------------------------------------------------------------
    // ENGELLEME ÖRNEĞİ
    // ---------------------------------------------------------------
    private async Task<int> CreateBlockPairAsync(List<User> users)
    {
        if (users.Count < 4) return 0;
        var a = users[0];
        var b = users[1];
        await _unitOfWork.BlockedUsers.AddAsync(new BlockedUser { BlockerId = a.Id, BlockedId = b.Id });
        await _unitOfWork.SaveChangesAsync();
        return 1;
    }

    // ---------------------------------------------------------------
    // HEDEF HESABA BAĞLAMA
    // ---------------------------------------------------------------
    private async Task<int> ConnectToTargetAsync(User target, List<User> users)
    {
        int connected = 0;
        var connectors = users.OrderBy(_ => _rng.Next()).Take(20).ToList();
        var targetWorkouts = await _unitOfWork.Workouts.GetByUserIdAsync(target.Id);
        var targetWorkoutList = targetWorkouts.ToList();

        foreach (var demoUser in connectors)
        {
            await _unitOfWork.Follows.AddAsync(new Follow
            {
                FollowerId = demoUser.Id,
                FollowingId = target.Id,
                IsAccepted = true
            });

            if (_rng.NextDouble() < 0.5)
            {
                await _unitOfWork.Follows.AddAsync(new Follow
                {
                    FollowerId = target.Id,
                    FollowingId = demoUser.Id,
                    IsAccepted = true
                });
            }

            if (targetWorkoutList.Count > 0)
            {
                var workout = targetWorkoutList[_rng.Next(targetWorkoutList.Count)];
                if (_rng.NextDouble() < 0.6)
                {
                    await _unitOfWork.Likes.AddAsync(new Like { UserId = demoUser.Id, WorkoutId = workout.Id });
                }
                if (_rng.NextDouble() < 0.3)
                {
                    await _unitOfWork.Comments.AddAsync(new Comment
                    {
                        UserId = demoUser.Id,
                        WorkoutId = workout.Id,
                        Content = Comments[_rng.Next(Comments.Length)],
                        CreatedAt = DateTime.UtcNow.AddHours(-_rng.Next(1, 48))
                    });
                }
            }

            if (_rng.NextDouble() < 0.3)
            {
                var conversation = new Conversation
                {
                    UserOneId = demoUser.Id,
                    UserTwoId = target.Id,
                    IsAccepted = true
                };
                await _unitOfWork.Conversations.AddAsync(conversation);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.Messages.AddAsync(new Message
                {
                    ConversationId = conversation.Id,
                    SenderId = demoUser.Id,
                    Content = "Selam! Antrenmanların çok motive edici 💪",
                    IsRead = false,
                    IsDelivered = true,
                    CreatedAt = DateTime.UtcNow.AddHours(-_rng.Next(1, 24))
                });
                conversation.LastMessageAt = DateTime.UtcNow;
                _unitOfWork.Conversations.Update(conversation);
            }

            connected++;
        }

        await _unitOfWork.SaveChangesAsync();
        return connected;
    }
    private static List<int> ParsePreferredTypes(string? typesString)
    {
        if (string.IsNullOrEmpty(typesString))
            return new List<int>();

        return typesString.Split(',', StringSplitOptions.RemoveEmptyEntries)
        .Select(int.Parse)
        .ToList();
    }

    private async Task<int> EnsureWorkoutPartnersForTargetAsync(User target, List<User> pool)
    {
        if (string.IsNullOrWhiteSpace(target.City))
        {
            target.City = Cities[_rng.Next(Cities.Length)];
            _unitOfWork.Users.Update(target);
        }

        var targetTypes = ParsePreferredTypes(target.PreferredWorkoutTypes);
        if (targetTypes.Count == 0)
        {
            targetTypes = new List<int> { _rng.Next(0, 6) };
            target.PreferredWorkoutTypes = string.Join(",", targetTypes);
            _unitOfWork.Users.Update(target);
        }

        await _unitOfWork.SaveChangesAsync();

        var candidates = pool.Where(u => u.Id != target.Id).OrderBy(_ => _rng.Next()).Take(6).ToList();
        var allFollows = await _unitOfWork.Follows.GetAllAsync();

        int ensured = 0;
        foreach (var candidate in candidates)
        {
            candidate.City = target.City;

            var candidateTypes = ParsePreferredTypes(candidate.PreferredWorkoutTypes);
            var guaranteedType = targetTypes[_rng.Next(targetTypes.Count)];
            if (!candidateTypes.Contains(guaranteedType))
                candidateTypes.Add(guaranteedType);
            candidate.PreferredWorkoutTypes = string.Join(",", candidateTypes.Distinct());

            _unitOfWork.Users.Update(candidate);

            var existingFollow = allFollows.FirstOrDefault(f => f.FollowerId == target.Id && f.FollowingId == candidate.Id);
            if (existingFollow != null)
            {
                _unitOfWork.Follows.Delete(existingFollow);
            }

            ensured++;
        }

        await _unitOfWork.SaveChangesAsync();
        return ensured;
    }



    // ---------------------------------------------------------------
    // TEMİZLEME
    // ---------------------------------------------------------------
    public async Task<SeedResultDto> ClearAsync()
    {
        var allUsers = await _unitOfWork.Users.GetAllAsync();
        var demoUsers = allUsers.Where(u => u.Username.StartsWith(SeedPrefix)).ToList();
        if (demoUsers.Count == 0)
        {
            return new SeedResultDto { Success = false, Message = "Silinecek demo verisi bulunamadı." };
        }
        var demoIds = demoUsers.Select(u => u.Id).ToHashSet();

        var demoWorkouts = (await _unitOfWork.Workouts.GetAllAsync()).Where(w => demoIds.Contains(w.UserId)).ToList();
        var demoWorkoutIds = demoWorkouts.Select(w => w.Id).ToHashSet();

        var demoConversations = (await _unitOfWork.Conversations.GetAllAsync())
        .Where(c => demoIds.Contains(c.UserOneId) || demoIds.Contains(c.UserTwoId)).ToList();
        var demoConversationIds = demoConversations.Select(c => c.Id).ToHashSet();

        var demoStories = (await _unitOfWork.Stories.GetAllAsync()).Where(s => demoIds.Contains(s.UserId)).ToList();
        var demoStoryIds = demoStories.Select(s => s.Id).ToHashSet();

        foreach (var v in (await _unitOfWork.StoryViews.GetAllAsync()).Where(v => demoStoryIds.Contains(v.StoryId) || demoIds.Contains(v.ViewerId)))
            _unitOfWork.StoryViews.Delete(v);
        foreach (var s in demoStories)
            _unitOfWork.Stories.Delete(s);

        foreach (var p in (await _unitOfWork.PinnedConversations.GetAllAsync()).Where(p => demoIds.Contains(p.UserId) || demoConversationIds.Contains(p.ConversationId)))
            _unitOfWork.PinnedConversations.Delete(p);

        foreach (var r in (await _unitOfWork.MessageReactions.GetAllAsync()).Where(r => demoIds.Contains(r.UserId)))
            _unitOfWork.MessageReactions.Delete(r);
        foreach (var d in (await _unitOfWork.MessageDeletions.GetAllAsync()).Where(d => demoIds.Contains(d.UserId)))
            _unitOfWork.MessageDeletions.Delete(d);
        foreach (var m in (await _unitOfWork.Messages.GetAllAsync()).Where(m => demoConversationIds.Contains(m.ConversationId)))
            _unitOfWork.Messages.Delete(m);
        foreach (var c in demoConversations)
            _unitOfWork.Conversations.Delete(c);

        foreach (var n in (await _unitOfWork.Notifications.GetAllAsync()).Where(n => demoIds.Contains(n.UserId) || (n.RelatedUserId != null && demoIds.Contains(n.RelatedUserId))))
            _unitOfWork.Notifications.Delete(n);

        foreach (var ua in (await _unitOfWork.UserAchievements.GetAllAsync()).Where(a => demoIds.Contains(a.UserId)))
            _unitOfWork.UserAchievements.Delete(ua);

        foreach (var sw in (await _unitOfWork.SavedWorkouts.GetAllAsync()).Where(s => demoIds.Contains(s.UserId) || demoWorkoutIds.Contains(s.WorkoutId)))
            _unitOfWork.SavedWorkouts.Delete(sw);

        foreach (var r in (await _unitOfWork.Reposts.GetAllAsync()).Where(r => demoIds.Contains(r.UserId) || demoWorkoutIds.Contains(r.WorkoutId)))
            _unitOfWork.Reposts.Delete(r);

        foreach (var t in (await _unitOfWork.WorkoutTemplates.GetAllAsync()).Where(t => demoIds.Contains(t.UserId)))
            _unitOfWork.WorkoutTemplates.Delete(t);

        foreach (var c in (await _unitOfWork.Comments.GetAllAsync()).Where(c => demoIds.Contains(c.UserId) || demoWorkoutIds.Contains(c.WorkoutId)))
            _unitOfWork.Comments.Delete(c);

        foreach (var l in (await _unitOfWork.Likes.GetAllAsync()).Where(l => demoIds.Contains(l.UserId) || demoWorkoutIds.Contains(l.WorkoutId)))
            _unitOfWork.Likes.Delete(l);

        foreach (var w in demoWorkouts)
            _unitOfWork.Workouts.Delete(w);

        var demoGroups = (await _unitOfWork.Groups.GetAllAsync()).Where(g => demoIds.Contains(g.CreatedByUserId)).ToList();
        var demoGroupIds = demoGroups.Select(g => g.Id).ToHashSet();
        foreach (var gm in (await _unitOfWork.GroupMembers.GetAllAsync()).Where(gm => demoGroupIds.Contains(gm.GroupId) || demoIds.Contains(gm.UserId)))
            _unitOfWork.GroupMembers.Delete(gm);
        foreach (var g in demoGroups)
            _unitOfWork.Groups.Delete(g);

        foreach (var b in (await _unitOfWork.BlockedUsers.GetAllAsync()).Where(b => demoIds.Contains(b.BlockerId) || demoIds.Contains(b.BlockedId)))
            _unitOfWork.BlockedUsers.Delete(b);

        foreach (var f in (await _unitOfWork.Follows.GetAllAsync()).Where(f => demoIds.Contains(f.FollowerId) || demoIds.Contains(f.FollowingId)))
            _unitOfWork.Follows.Delete(f);

        foreach (var u in demoUsers)
            _unitOfWork.Users.Delete(u);

        await _unitOfWork.SaveChangesAsync();

        return new SeedResultDto
        {
            Success = true,
            Message = $"{demoUsers.Count} demo kullanıcı ve tüm ilişkili verileri silindi."
        };
    }
}