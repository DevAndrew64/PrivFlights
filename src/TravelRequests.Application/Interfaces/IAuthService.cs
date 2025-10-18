using TravelRequests.Application.DTOs.Auth;

namespace TravelRequests.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto> RegisterAsync(RegisterDto registerDto);
    Task<LoginResponseDto> LoginAsync(LoginDto loginDto);
    Task<PasswordResetResponseDto> RequestPasswordResetAsync(RequestPasswordResetDto request);
    Task<bool> ResetPasswordAsync(ResetPasswordDto resetDto);
}