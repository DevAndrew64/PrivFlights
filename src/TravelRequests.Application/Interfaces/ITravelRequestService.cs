using TravelRequests.Application.DTOs.TravelRequest;

namespace TravelRequests.Application.Interfaces;

public interface ITravelRequestService
{
    Task<TravelRequestResponseDto> CreateAsync(CreateTravelRequestDto dto, int userId);
    Task<IEnumerable<TravelRequestResponseDto>> GetUserRequestsAsync(int userId);
    Task<IEnumerable<TravelRequestResponseDto>> GetAllRequestsAsync();
    Task<TravelRequestResponseDto?> GetByIdAsync(int id, int userId, string userRole);
    Task<bool> UpdateStatusAsync(int id, UpdateTravelRequestStatusDto dto, string userRole);
}