using Xunit;
using Moq;
using TravelRequests.Application.Services;
using TravelRequests.Application.Interfaces;
using TravelRequests.Domain.Entities;
using TravelRequests.Application.DTOs.TravelRequest;

namespace TravelRequests.Tests.Services;

// unidades de pruebas para el servicio, desconozco algo como preparar estas pruebas, asi que hice pruebas basicas y me apoye con IA para
// generarlas :P

public class TravelRequestServiceTests
{
    private readonly Mock<IRepository<TravelRequest>> _requestRepositoryMock;
    private readonly Mock<IRepository<User>> _userRepositoryMock;
    private readonly TravelRequestService _service;

    public TravelRequestServiceTests()
    {
        _requestRepositoryMock = new Mock<IRepository<TravelRequest>>();
        _userRepositoryMock = new Mock<IRepository<User>>();

        _service = new TravelRequestService(
            _requestRepositoryMock.Object,
            _userRepositoryMock.Object
        );
    }

    [Fact]
    public async Task CreateAsync_WithValidData_ShouldCreateRequest()
    {
        // Arrange
        var dto = new CreateTravelRequestDto
        {
            OriginCity = "Bogotá",
            DestinationCity = "Medellín",
            DepartureDate = DateTime.UtcNow.AddDays(5),
            ReturnDate = DateTime.UtcNow.AddDays(10),
            Justification = "Reunión de negocios importante"
        };

        var user = new User { Id = 1, Name = "Test User", Email = "test@test.com" };

        _requestRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<TravelRequest>()))
            .ReturnsAsync((TravelRequest tr) => { tr.Id = 1; return tr; });

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(user);

        // Act
        var result = await _service.CreateAsync(dto, 1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(dto.OriginCity, result.OriginCity);
        Assert.Equal(dto.DestinationCity, result.DestinationCity);
        Assert.Equal("Pendiente", result.Status);
    }

    [Fact]
    public async Task CreateAsync_WithSameCities_ShouldThrowException()
    {
        // Arrange
        var dto = new CreateTravelRequestDto
        {
            OriginCity = "Bogotá",
            DestinationCity = "Bogotá",
            DepartureDate = DateTime.UtcNow.AddDays(5),
            ReturnDate = DateTime.UtcNow.AddDays(10),
            Justification = "Test"
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _service.CreateAsync(dto, 1)
        );
    }

    [Fact]
    public async Task CreateAsync_WithInvalidDates_ShouldThrowException()
    {
        // Arrange
        var dto = new CreateTravelRequestDto
        {
            OriginCity = "Bogotá",
            DestinationCity = "Medellín",
            DepartureDate = DateTime.UtcNow.AddDays(10),
            ReturnDate = DateTime.UtcNow.AddDays(5), // Fecha de regreso antes que ida
            Justification = "Test"
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _service.CreateAsync(dto, 1)
        );
    }

    [Fact]
    public async Task UpdateStatusAsync_AsAprobador_ShouldUpdateStatus()
    {
        // Arrange
        var request = new TravelRequest
        {
            Id = 1,
            Status = "Pendiente",
            OriginCity = "Bogotá",
            DestinationCity = "Cali",
            DepartureDate = DateTime.UtcNow.AddDays(5),
            ReturnDate = DateTime.UtcNow.AddDays(10),
            Justification = "Test"
        };

        var dto = new UpdateTravelRequestStatusDto { Status = "Aprobada" };

        _requestRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(request);

        _requestRepositoryMock
            .Setup(x => x.UpdateAsync(It.IsAny<TravelRequest>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.UpdateStatusAsync(1, dto, "Aprobador");

        // Assert
        Assert.True(result);
        _requestRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<TravelRequest>()), Times.Once);
    }

    [Fact]
    public async Task UpdateStatusAsync_AsSolicitante_ShouldThrowUnauthorizedException()
    {
        // Arrange
        var dto = new UpdateTravelRequestStatusDto { Status = "Aprobada" };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await _service.UpdateStatusAsync(1, dto, "Solicitante")
        );
    }
}