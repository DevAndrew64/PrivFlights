namespace TravelRequests.Application.DTOs.TravelRequest;

public class UpdateTravelRequestStatusDto
{
    public string Status { get; set; } = string.Empty; // "Aprobada" o "Rechazada"
}