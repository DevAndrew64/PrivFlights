using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TravelRequests.Application.DTOs.TravelRequest;
using TravelRequests.Application.Interfaces;
using TravelRequests.Api.Models;
using FluentValidation;

namespace TravelRequests.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TravelRequestsController : ControllerBase
{
    private readonly ITravelRequestService _travelRequestService;
    private readonly IValidator<CreateTravelRequestDto> _createValidator;
    private readonly ILogger<TravelRequestsController> _logger;

    public TravelRequestsController(
        ITravelRequestService travelRequestService,
        IValidator<CreateTravelRequestDto> createValidator,
        ILogger<TravelRequestsController> logger)
    {
        _travelRequestService = travelRequestService;
        _createValidator = createValidator;
        _logger = logger;
    }

    /// <summary>
    /// Crear una nueva solicitud de viaje
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<TravelRequestResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateTravelRequest([FromBody] CreateTravelRequestDto dto)
    {
        var validationResult = await _createValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<object>.ErrorResponse("Errores de validación", errors));
        }

        var userId = GetUserId();

        try
        {
            var response = await _travelRequestService.CreateAsync(dto, userId);
            _logger.LogInformation("Solicitud de viaje creada por usuario {UserId}", userId);
            return CreatedAtAction(nameof(GetTravelRequestById), new { id = response.Id },
                ApiResponse<TravelRequestResponseDto>.SuccessResponse(response, "Solicitud creada exitosamente"));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(ex.Message));
        }
    }

    /// <summary>
    /// Obtener solicitudes del usuario autenticado
    /// </summary>
    [HttpGet("my-requests")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<TravelRequestResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyTravelRequests()
    {
        var userId = GetUserId();
        var requests = await _travelRequestService.GetUserRequestsAsync(userId);
        return Ok(ApiResponse<IEnumerable<TravelRequestResponseDto>>.SuccessResponse(requests, "Solicitudes obtenidas exitosamente"));
    }

    /// <summary>
    /// Obtener todas las solicitudes (solo para Aprobadores)
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Aprobador")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<TravelRequestResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllTravelRequests()
    {
        var requests = await _travelRequestService.GetAllRequestsAsync();
        return Ok(ApiResponse<IEnumerable<TravelRequestResponseDto>>.SuccessResponse(requests, "Solicitudes obtenidas exitosamente"));
    }

    /// <summary>
    /// Obtener una solicitud por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<TravelRequestResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTravelRequestById(int id)
    {
        var userId = GetUserId();
        var userRole = GetUserRole();

        try
        {
            var request = await _travelRequestService.GetByIdAsync(id, userId, userRole);
            if (request == null)
            {
                return NotFound(ApiResponse<object>.ErrorResponse("Solicitud no encontrada"));
            }

            return Ok(ApiResponse<TravelRequestResponseDto>.SuccessResponse(request, "Solicitud obtenida exitosamente"));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid();
        }
    }

    /// <summary>
    /// Actualizar el estado de una solicitud (solo para Aprobadores)
    /// </summary>
    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Aprobador")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTravelRequestStatus(int id, [FromBody] UpdateTravelRequestStatusDto dto)
    {
        var userRole = GetUserRole();

        try
        {
            var result = await _travelRequestService.UpdateStatusAsync(id, dto, userRole);
            if (!result)
            {
                return NotFound(ApiResponse<object>.ErrorResponse("Solicitud no encontrada"));
            }

            _logger.LogInformation("Estado de solicitud {RequestId} actualizado a {Status}", id, dto.Status);
            return Ok(ApiResponse<bool>.SuccessResponse(result, "Estado actualizado exitosamente"));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(ex.Message));
        }
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    private string GetUserRole()
    {
        return User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
    }
}