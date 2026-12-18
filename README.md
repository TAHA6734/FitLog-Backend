# FitLog Backend

ASP.NET Core (.NET 10) Web API + SQL Server + SignalR.

## Yerel kurulum

1. `Fitlog.API/appsettings.Development.example.json` dosyasını `Fitlog.API/appsettings.Development.json` adıyla kopyalayın ve kendi değerlerinizi girin
   (bağlantı cümlesi, en az 32 karakterlik `Jwt:Secret`, SMTP, Cloudinary, iyzico sandbox anahtarları).
   Bu dosya `.gitignore` içindedir, **asla commit'lenmez**.
   Alternatif olarak `dotnet user-secrets` veya ortam değişkenleri (ör. `Jwt__Secret`, `ConnectionStrings__DefaultConnection`) kullanılabilir.
2. Veritabanını oluşturun: `dotnet ef database update -p FitLog.Infrastructure -s Fitlog.API`
3. Çalıştırın: `dotnet run --project Fitlog.API` (Swagger: https://localhost:7203/swagger)

## Notlar

- `Cors:AllowedOrigins` yalnızca listelenen frontend adreslerine izin verir (varsayılan `http://localhost:5173`).
- `/api/DevSeed/*` ve `PUT /api/User/me/premium` (ücretsiz premium test anahtarı) yalnızca `Development` ortamında çalışır.
- Giriş/kayıt/şifre sıfırlama uç noktalarında IP başına dakikada 10 istek sınırı vardır (`RateLimiting:AuthPermitPerMinute`).
- Şifre sıfırlama kodları 3 dakika geçerlidir ve 5 hatalı denemeden sonra iptal edilir.
  Sunum sırasında tüm kodları tek bir adrese yönlendirmek için `SmtpSettings:OverrideRecipient` kullanılabilir.
