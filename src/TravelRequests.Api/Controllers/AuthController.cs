using Microsoft.AspNetCore.Mvc;
using TravelRequests.Application.DTOs.Auth;
using TravelRequests.Application.Interfaces;
using TravelRequests.Api.Models;
using FluentValidation;

namespace TravelRequests.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IValidator<RegisterDto> _registerValidator;
    private readonly IValidator<LoginDto> _loginValidator;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IAuthService authService,
        IValidator<RegisterDto> registerValidator,
        IValidator<LoginDto> loginValidator,
        ILogger<AuthController> logger)
    {
        _authService = authService;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
        _logger = logger;
    }

    /// <summary>
    /// Registrar un nuevo usuario
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        var validationResult = await _registerValidator.ValidateAsync(registerDto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<object>.ErrorResponse("Errores de validación", errors));
        }

        try
        {
            var response = await _authService.RegisterAsync(registerDto);
            _logger.LogInformation("Usuario registrado exitosamente: {Email}", registerDto.Email);
            return CreatedAtAction(nameof(Register), ApiResponse<LoginResponseDto>.SuccessResponse(response, "Usuario registrado exitosamente"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Error al registrar usuario: {Message}", ex.Message);
            return BadRequest(ApiResponse<object>.ErrorResponse(ex.Message));
        }
    }

    /// <summary>
    /// Iniciar sesión
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var validationResult = await _loginValidator.ValidateAsync(loginDto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<object>.ErrorResponse("Errores de validación", errors));
        }

        try
        {
            var response = await _authService.LoginAsync(loginDto);
            _logger.LogInformation("Usuario autenticado exitosamente: {Email}", loginDto.Email);
            return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(response, "Inicio de sesión exitoso"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Intento de login fallido para: {Email}", loginDto.Email);
            return Unauthorized(ApiResponse<object>.ErrorResponse(ex.Message));
        }
    }

    /// <summary>
    /// Solicitar código de recuperación de contraseña
    /// </summary>
    [HttpPost("request-password-reset")]
    [ProducesResponseType(typeof(ApiResponse<PasswordResetResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RequestPasswordReset([FromBody] RequestPasswordResetDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return BadRequest(ApiResponse<object>.ErrorResponse("El email es requerido"));
        }

        try
        {
            var response = await _authService.RequestPasswordResetAsync(request);
            _logger.LogInformation("Código de recuperación generado para: {Email}", request.Email);
            return Ok(ApiResponse<PasswordResetResponseDto>.SuccessResponse(response, "Código de recuperación generado"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Error al solicitar recuperación de contraseña: {Message}", ex.Message);
            return BadRequest(ApiResponse<object>.ErrorResponse(ex.Message));
        }
    }

    /// <summary>
    /// Restablecer contraseña con código de verificación
    /// </summary>
    [HttpPost("reset-password")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto resetDto)
    {
        if (string.IsNullOrWhiteSpace(resetDto.Email) ||
            string.IsNullOrWhiteSpace(resetDto.Code) ||
            string.IsNullOrWhiteSpace(resetDto.NewPassword))
        {
            return BadRequest(ApiResponse<object>.ErrorResponse("Todos los campos son requeridos"));
        }

        try
        {
            var result = await _authService.ResetPasswordAsync(resetDto);
            _logger.LogInformation("Contraseña restablecida exitosamente para: {Email}", resetDto.Email);
            return Ok(ApiResponse<bool>.SuccessResponse(result, "Contraseña restablecida exitosamente"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Error al restablecer contraseña: {Message}", ex.Message);
            return BadRequest(ApiResponse<object>.ErrorResponse(ex.Message));
        }
    }
}