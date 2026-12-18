using FitLog.Application.DTOs.Auth;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Exceptions;
using FitLog.Domain.Interfaces;
using Google.Apis.Auth;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;

namespace FitLog.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;

    private const int ResetCodeValidityMinutes = 3;
    private const int MaxResetCodeAttempts = 5;

    public AuthService(IUnitOfWork unitOfWork, ITokenService tokenService, IPasswordHasher passwordHasher, IEmailService emailService, IConfiguration configuration)
    {
        _configuration = configuration;
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
        _emailService = emailService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        dto.Username = dto.Username.Trim();
        dto.Email = dto.Email.Trim().ToLowerInvariant();

        var exists = await _unitOfWork.Users.ExistsAsync(dto.Username, dto.Email);
        if (exists)
            throw new ValidationException("Bu kullanıcı adı veya e-posta zaten kullanılıyor.");

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = _passwordHasher.Hash(dto.Password)
        };

        var refreshToken = _tokenService.GenerateRefreshToken();
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        var accessToken = _tokenService.GenerateAccessToken(user);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            UserId = user.Id,
            Username = user.Username,
            HasCompletedOnboarding = user.HasCompletedOnboarding
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _unitOfWork.Users.GetByEmailAsync(dto.Email.Trim().ToLowerInvariant());
        if (user == null || !_passwordHasher.Verify(dto.Password, user.PasswordHash))
            throw new ValidationException("E-posta veya şifre hatalı.");

        var refreshToken = _tokenService.GenerateRefreshToken();
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();

        var accessToken = _tokenService.GenerateAccessToken(user);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            UserId = user.Id,
            Username = user.Username,
            HasCompletedOnboarding = user.HasCompletedOnboarding
        };
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            throw new UnauthorizedActionException("Geçersiz veya süresi dolmuş refresh token.");

        var user = await _unitOfWork.Users.GetByRefreshTokenAsync(refreshToken);

        if (user == null || user.RefreshTokenExpiryTime < DateTime.UtcNow)
            throw new UnauthorizedActionException("Geçersiz veya süresi dolmuş refresh token.");

        var newRefreshToken = _tokenService.GenerateRefreshToken();
        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();

        var accessToken = _tokenService.GenerateAccessToken(user);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken,
            UserId = user.Id,
            Username = user.Username,
            HasCompletedOnboarding = user.HasCompletedOnboarding
        };
    }

    public async Task<AuthResponseDto> GoogleLoginAsync(string idToken)
    {
        Google.Apis.Auth.GoogleJsonWebSignature.Payload payload;

        var googleClientId = _configuration["Google:ClientId"];
        if (string.IsNullOrWhiteSpace(googleClientId))
            throw new ValidationException("Google ile giriş sunucuda yapılandırılmamış.");

        try
        {
            // Audience kontrolü: token'ın bizim uygulamamız için üretildiğinden emin ol.
            // Aksi halde başka bir uygulama için alınmış bir Google token'ı ile giriş yapılabilir.
            var settings = new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new[] { googleClientId }
            };
            payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);
        }
        catch
        {
            throw new ValidationException("Geçersiz Google token'ı.");
        }

        if (!payload.EmailVerified || string.IsNullOrWhiteSpace(payload.Email))
            throw new ValidationException("Google hesabının e-posta adresi doğrulanmamış.");

        var email = payload.Email.Trim().ToLowerInvariant();
        var user = await _unitOfWork.Users.GetByEmailAsync(email);

        if (user == null)
        {
            // İlk kez Google ile giriş yapıyor, otomatik hesap oluştur
            var baseUsername = new string(email.Split('@')[0].Where(char.IsLetterOrDigit).ToArray());
            if (baseUsername.Length < 3) baseUsername = "fitlog" + baseUsername;
            if (baseUsername.Length > 24) baseUsername = baseUsername[..24];
            var username = baseUsername;
            var counter = 1;

            while (await _unitOfWork.Users.GetByUsernameAsync(username) != null)
            {
                username = $"{baseUsername}{counter}";
                counter++;
            }

            user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = _passwordHasher.Hash(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))), // rastgele, kullanılmayacak
                ProfilePhotoUrl = payload.Picture
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();
        }

        var refreshToken = _tokenService.GenerateRefreshToken();
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();

        var accessToken = _tokenService.GenerateAccessToken(user);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            UserId = user.Id,
            Username = user.Username,
            HasCompletedOnboarding = user.HasCompletedOnboarding
        };
    }

    public async Task RequestPasswordResetAsync(ForgotPasswordDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email))
            throw new ValidationException("E-posta boş olamaz.");

        var user = await _unitOfWork.Users.GetByEmailAsync(dto.Email.Trim().ToLowerInvariant());

        // Hesap var mı yok mu bilgisini dışarı sızdırmamak için (user enumeration)
        // kayıtlı olmayan e-postalarda da sessizce başarılı dönülür.
        if (user == null)
            return;

        // Önceki kullanılmamış kodları geçersiz kıl
        var oldCodes = await _unitOfWork.PasswordResetCodes.FindAsync(c => c.UserId == user.Id && !c.IsUsed);
        foreach (var old in oldCodes)
        {
            old.IsUsed = true;
            _unitOfWork.PasswordResetCodes.Update(old);
        }

        // Kriptografik olarak güvenli rastgele 6 haneli kod
        var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

        var resetCode = new PasswordResetCode
        {
            UserId = user.Id,
            Code = code,
            ExpiresAt = DateTime.UtcNow.AddMinutes(ResetCodeValidityMinutes)
        };
        await _unitOfWork.PasswordResetCodes.AddAsync(resetCode);
        await _unitOfWork.SaveChangesAsync();

        // Geliştirme/sunum ortamında tüm kodlar tek bir test adresine yönlendirilebilir
        // (SmtpSettings:OverrideRecipient). Boşsa kod kullanıcının kendi adresine gider.
        var overrideRecipient = _configuration["SmtpSettings:OverrideRecipient"];
        var recipient = string.IsNullOrWhiteSpace(overrideRecipient) ? user.Email : overrideRecipient;

        await _emailService.SendPasswordResetCodeAsync(recipient, user.Username, code);
    }

    public async Task ResetPasswordAsync(ResetPasswordDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.NewPassword) || dto.NewPassword.Length < 6)
            throw new ValidationException("Yeni şifre en az 6 karakter olmalı.");

        var user = await _unitOfWork.Users.GetByEmailAsync(dto.Email.Trim().ToLowerInvariant());
        if (user == null)
            throw new ValidationException("Kod geçersiz veya süresi dolmuş.");

        var activeCodes = await _unitOfWork.PasswordResetCodes.FindAsync(c => c.UserId == user.Id && !c.IsUsed);
        var resetCode = activeCodes
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefault();

        if (resetCode == null || resetCode.ExpiresAt < DateTime.UtcNow)
            throw new ValidationException("Kod geçersiz veya süresi dolmuş. Lütfen yeni kod isteyin.");

        var codeMatches = CryptographicOperations.FixedTimeEquals(
            System.Text.Encoding.UTF8.GetBytes(resetCode.Code),
            System.Text.Encoding.UTF8.GetBytes(dto.Code?.Trim() ?? string.Empty));

        if (!codeMatches)
        {
            // 6 haneli kodun kaba kuvvetle (brute-force) denenmesini engellemek için
            // belirli sayıda yanlış denemeden sonra kod geçersiz kılınır.
            resetCode.FailedAttempts++;
            if (resetCode.FailedAttempts >= MaxResetCodeAttempts)
                resetCode.IsUsed = true;
            _unitOfWork.PasswordResetCodes.Update(resetCode);
            await _unitOfWork.SaveChangesAsync();

            throw new ValidationException(resetCode.IsUsed
                ? "Çok fazla hatalı deneme yapıldı. Lütfen yeni kod isteyin."
                : "Kod hatalı.");
        }

        user.PasswordHash = _passwordHasher.Hash(dto.NewPassword);
        // Şifre değişince açık oturumların refresh token'ı geçersiz olsun
        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        _unitOfWork.Users.Update(user);

        resetCode.IsUsed = true;
        _unitOfWork.PasswordResetCodes.Update(resetCode);

        await _unitOfWork.SaveChangesAsync();
    }
}
