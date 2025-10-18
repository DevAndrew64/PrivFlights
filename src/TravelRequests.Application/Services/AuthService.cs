using TravelRequests.Application.DTOs.Auth;
using TravelRequests.Application.Interfaces;
using TravelRequests.Domain.Entities;
using BCrypt.Net;

namespace TravelRequests.Application.Services;

public class AuthService : IAuthService
{
    private readonly IRepository<User> _userRepository;
    private readonly IRepository<PasswordResetCode> _passwordResetRepository;
    private readonly IJwtService _jwtService;

    public AuthService(
        IRepository<User> userRepository,
        IRepository<PasswordResetCode> passwordResetRepository,
        IJwtService jwtService)
    {
        _userRepository = userRepository;
        _passwordResetRepository = passwordResetRepository;
        _jwtService = jwtService;
    }

    public async Task<LoginResponseDto> RegisterAsync(RegisterDto registerDto)
    {
        // Verificar si el email ya existe
        var existingUser = await _userRepository.FirstOrDefaultAsync(u => u.Email == registerDto.Email);
        if (existingUser != null)
        {
            throw new InvalidOperationException("El email ya está registrado");
        }

        // Validar rol
        if (registerDto.Role != "Solicitante" && registerDto.Role != "Aprobador")
        {
            throw new InvalidOperationException("Rol inválido. Debe ser 'Solicitante' o 'Aprobador'");
        }

        // Crear nuevo usuario
        var user = new User
        {
            Name = registerDto.Name,
            Email = registerDto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
            Role = registerDto.Role,
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user);

        // Generar token
        var token = _jwtService.GenerateToken(user);

        return new LoginResponseDto
        {
            Token = token,
            Email = user.Email,
            Name = user.Name,
            Role = user.Role
        };
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
    {
        // Buscar usuario por email
        var user = await _userRepository.FirstOrDefaultAsync(u => u.Email == loginDto.Email);
        if (user == null)
        {
            throw new UnauthorizedAccessException("Credenciales inválidas");
        }

        // Verificar contraseña
        if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Credenciales inválidas");
        }

        // Generar token
        var token = _jwtService.GenerateToken(user);

        return new LoginResponseDto
        {
            Token = token,
            Email = user.Email,
            Name = user.Name,
            Role = user.Role
        };
    }

    public async Task<PasswordResetResponseDto> RequestPasswordResetAsync(RequestPasswordResetDto request)
    {
        // Buscar usuario
        var user = await _userRepository.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user == null)
        {
            throw new InvalidOperationException("Usuario no encontrado");
        }

        // Generar código de 6 dígitos
        var code = new Random().Next(100000, 999999).ToString();

        // Crear registro de código
        var resetCode = new PasswordResetCode
        {
            UserId = user.Id,
            Code = code,
            ExpiresAt = DateTime.UtcNow.AddMinutes(5),
            IsUsed = false,
            CreatedAt = DateTime.UtcNow
        };

        await _passwordResetRepository.AddAsync(resetCode);

        return new PasswordResetResponseDto
        {
            Message = "Código de recuperación generado exitosamente",
            Code = code // En producción esto se enviaría por email
        };
    }

    public async Task<bool> ResetPasswordAsync(ResetPasswordDto resetDto)
    {
        // Buscar usuario
        var user = await _userRepository.FirstOrDefaultAsync(u => u.Email == resetDto.Email);
        if (user == null)
        {
            throw new InvalidOperationException("Usuario no encontrado");
        }

        // Buscar código válido
        var resetCode = await _passwordResetRepository.FirstOrDefaultAsync(rc =>
            rc.UserId == user.Id &&
            rc.Code == resetDto.Code &&
            !rc.IsUsed &&
            rc.ExpiresAt > DateTime.UtcNow
        );

        if (resetCode == null)
        {
            throw new InvalidOperationException("Código inválido o expirado");
        }

        // Actualizar contraseña
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(resetDto.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user);

        // Marcar código como usado -importante-
        resetCode.IsUsed = true;
        await _passwordResetRepository.UpdateAsync(resetCode);

        return true;
    }
}