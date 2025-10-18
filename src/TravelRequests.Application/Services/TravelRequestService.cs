using TravelRequests.Application.DTOs.TravelRequest;
using TravelRequests.Application.Interfaces;
using TravelRequests.Domain.Entities;

namespace TravelRequests.Application.Services;

public class TravelRequestService : ITravelRequestService
{
    private readonly IRepository<TravelRequest> _requestRepository;
    private readonly IRepository<User> _userRepository;

    public TravelRequestService(
        IRepository<TravelRequest> requestRepository,
        IRepository<User> userRepository)
    {
        _requestRepository = requestRepository;
        _userRepository = userRepository;
    }

    public async Task<TravelRequestResponseDto> CreateAsync(CreateTravelRequestDto dto, int userId)
    {
        // Validaciones
        if (dto.OriginCity.Equals(dto.DestinationCity, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("La ciudad de origen no puede ser igual a la de destino");
        }

        if (dto.ReturnDate <= dto.DepartureDate)
        {
            throw new InvalidOperationException("La fecha de regreso debe ser posterior a la fecha de ida");
        }

        if (dto.DepartureDate < DateTime.UtcNow.Date)
        {
            throw new InvalidOperationException("La fecha de ida no puede ser en el pasado");
        }

        // Crear solicitud
        var request = new TravelRequest
        {
            OriginCity = dto.OriginCity,
            DestinationCity = dto.DestinationCity,
            DepartureDate = dto.DepartureDate,
            ReturnDate = dto.ReturnDate,
            Justification = dto.Justification,
            Status = "Pendiente",
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        var createdRequest = await _requestRepository.AddAsync(request);

        // Obtener usuario
        var user = await _userRepository.GetByIdAsync(userId);

        return MapToDto(createdRequest, user!);
    }

    public async Task<IEnumerable<TravelRequestResponseDto>> GetUserRequestsAsync(int userId)
    {
        var requests = await _requestRepository.FindAsync(tr => tr.UserId == userId);
        var result = new List<TravelRequestResponseDto>();

        foreach (var request in requests.OrderByDescending(r => r.CreatedAt))
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);
            result.Add(MapToDto(request, user!));
        }

        return result;
    }

    public async Task<IEnumerable<TravelRequestResponseDto>> GetAllRequestsAsync()
    {
        var requests = await _requestRepository.GetAllAsync();
        var result = new List<TravelRequestResponseDto>();

        foreach (var request in requests.OrderByDescending(r => r.CreatedAt))
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);
            result.Add(MapToDto(request, user!));
        }

        return result;
    }

    public async Task<TravelRequestResponseDto?> GetByIdAsync(int id, int userId, string userRole)
    {
        var request = await _requestRepository.GetByIdAsync(id);

        if (request == null)
        {
            return null;
        }

        // Verificar permisos
        if (request.UserId != userId && userRole != "Aprobador")
        {
            throw new UnauthorizedAccessException("No tienes permisos para ver esta solicitud");
        }

        var user = await _userRepository.GetByIdAsync(request.UserId);
        return MapToDto(request, user!);
    }

    public async Task<bool> UpdateStatusAsync(int id, UpdateTravelRequestStatusDto dto, string userRole)
    {
        // Solo Aprobadores pueden cambiar el estado
        if (userRole != "Aprobador")
        {
            throw new UnauthorizedAccessException("Solo los Aprobadores pueden cambiar el estado de las solicitudes");
        }

        // Validar estado
        if (dto.Status != "Aprobada" && dto.Status != "Rechazada")
        {
            throw new InvalidOperationException("Estado inválido. Debe ser 'Aprobada' o 'Rechazada'");
        }

        var request = await _requestRepository.GetByIdAsync(id);
        if (request == null)
        {
            return false;
        }

        // No se puede cambiar el estado si ya fue procesada
        if (request.Status != "Pendiente")
        {
            throw new InvalidOperationException("No se puede cambiar el estado de una solicitud ya procesada");
        }

        request.Status = dto.Status;
        request.UpdatedAt = DateTime.UtcNow;
        await _requestRepository.UpdateAsync(request);

        return true;
    }

    private static TravelRequestResponseDto MapToDto(TravelRequest request, User user)
    {
        return new TravelRequestResponseDto
        {
            Id = request.Id,
            OriginCity = request.OriginCity,
            DestinationCity = request.DestinationCity,
            DepartureDate = request.DepartureDate,
            ReturnDate = request.ReturnDate,
            Justification = request.Justification,
            Status = request.Status,
            CreatedAt = request.CreatedAt,
            UserId = request.UserId,
            UserName = user.Name,
            UserEmail = user.Email
        };
    }
}