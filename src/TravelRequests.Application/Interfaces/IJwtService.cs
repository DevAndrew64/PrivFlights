using TravelRequests.Domain.Entities;

namespace TravelRequests.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user); // Genera un JWT token por usuario
}