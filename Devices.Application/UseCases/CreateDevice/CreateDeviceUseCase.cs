using Devices.Application.DTOs;
using Devices.Application.Interfaces;
using Devices.Domain.Entities;

namespace Devices.Application.UseCases.CreateDevice;

// Application use case responsible for creating a new device
// Orchestrates domain logic and persistence without exposing infrastructure concerns
public sealed class CreateDeviceUseCase
{
    private readonly IDeviceRepository _repository;

    // Repository abstraction is injected to respect Dependency Inversion Principle
    public CreateDeviceUseCase(IDeviceRepository repository)
    {
        _repository = repository;
    }

    // Executes the device creation workflow
    public async Task<DeviceResponse> ExecuteAsync(CreateDeviceCommand command)
    {
        // Delegates entity creation to the Domain layer
        // Ensures business rules are enforced inside the entity
        var device = Device.Create(command.Name, command.Brand);

        // Persists the newly created device
        await _repository.AddAsync(device);

        // Maps domain entity to response DTO
        return DeviceResponse.FromEntity(device);
    }
}
