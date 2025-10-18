using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelRequests.Application.DTOs.User;
using TravelRequests.Application.Interfaces;
using TravelRequests.Api.Models;

namespace TravelRequests.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Aprobador")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Obtener lista de todos los usuarios (solo para Aprobadores)
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(ApiResponse<IEnumerable<UserResponseDto>>.SuccessResponse(users, "Usuarios obtenidos exitosamente"));
    }

    /// <summary>
    /// Obtener un usuario por ID (solo para Aprobadores)
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUserById(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user == null)
        {
            return NotFound(ApiResponse<object>.ErrorResponse("Usuario no encontrado"));
        }

        return Ok(ApiResponse<UserResponseDto>.SuccessResponse(user, "Usuario obtenido exitosamente"));
    }
}