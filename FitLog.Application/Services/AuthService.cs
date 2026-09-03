using FitLog.Application.DTOs.Auth;
using FitLog.Application.Interfaces;
using FitLog.Domain.Entities;
using FitLog.Domain.Exceptions;
using FitLog.Domain.Interfaces;
using Google.Apis.Auth;

namespace FitLog.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEmailService _emailService;

    public AuthService(IUnitOfWork unitOfWork, ITokenService tokenService, IPasswordHasher passwordHasher, IEmailService emailService)
    {
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
        _emailService = emailService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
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
        var user = await _unitOfWork.Users.GetByEmailAsync(dto.Email);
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
        var users = await _unitOfWork.Users.GetAllAsync();
        var user = users.FirstOrDefault(u => u.RefreshToken == refreshToken);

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

        try
        {
            payload = await Google.Apis.Auth.GoogleJsonWebSignature.ValidateAsync(idToken);
        }
        catch
        {
            throw new ValidationException("Geçersiz Google token'ı.");
        }

        var user = await _unitOfWork.Users.GetByEmailAsync(payload.Email);

        if (user == null)
        {
            // İlk kez Google ile giriş yapıyor, otomatik hesap oluştur
            var baseUsername = payload.Email.Split('@')[0];
            var username = baseUsername;
            var counter = 1;

            while (await _unitOfWork.Users.ExistsAsync(username, payload.Email))
            {
                username = $"{baseUsername}{counter}";
                counter++;
            }

            user = new User
            {
                Username = username,
                Email = payload.Email,
                PasswordHash = _passwordHasher.Hash(Guid.NewGuid().ToString()), // rastgele, kullanılmayacak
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
        var user = await _unitOfWork.Users.GetByEmailAsync(dto.Email);  
        if(user == null)
        {
            throw new NotFoundException("Bu eposta adresine kayıtlı bir hesap bulunamadı");
        }
        var code = new Random().Next(100000,999999).ToString();

        var resetCode = new PasswordResetCode
        {
            UserId = user.Id,
            Code = code,
            ExpiresAt = DateTime.UtcNow.AddMinutes(1)
        };
        await _unitOfWork.PasswordResetCodes.AddAsync(resetCode);
        await _unitOfWork.SaveChangesAsync();

        await _emailService.SendPasswordResetCodeAsync("ttahakayra@gmail.com",user.Username,code);
    }

    public async Task ResetPasswordAsync(ResetPasswordDto dto)
    {
        var user = await _unitOfWork.Users.GetByEmailAsync(dto.Email);
        if (user == null)
            throw new ValidationException("Geçersiz istek.");

        var allCodes = await _unitOfWork.PasswordResetCodes.GetAllAsync();
        var resetCode = allCodes
            .Where(c=>c.UserId == user.Id && c.Code ==dto.Code && !c.IsUsed)
            .OrderByDescending(c=>c.CreatedAt)
            .FirstOrDefault();



        if (resetCode == null || resetCode.ExpiresAt < DateTime.UtcNow)
            throw new ValidationException("Kod geçersiz veya süresi dolmuş.");

        user.PasswordHash = _passwordHasher.Hash(dto.NewPassword);
        _unitOfWork.Users.Update(user);

        resetCode.IsUsed = true;
        _unitOfWork.PasswordResetCodes.Update(resetCode);


        await _unitOfWork.SaveChangesAsync();
    }
}
