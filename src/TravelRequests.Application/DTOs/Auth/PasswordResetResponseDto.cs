namespace TravelRequests.Application.DTOs.Auth;

public class PasswordResetResponseDto
{
    public string Message { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty; // Solo para simulación
}