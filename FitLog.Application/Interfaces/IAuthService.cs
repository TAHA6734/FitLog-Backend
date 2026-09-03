using FitLog.Application.DTOs.Auth;


namespace FitLog.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync (LoginDto loginDto);
        Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);
        Task<AuthResponseDto> GoogleLoginAsync(string idToken);
        Task RequestPasswordResetAsync(ForgotPasswordDto dto);
        Task ResetPasswordAsync(ResetPasswordDto dto);


    }
}
