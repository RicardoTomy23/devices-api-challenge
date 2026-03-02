using Devices.Application.DTOs;
using Devices.Application.Interfaces;
using Devices.Domain.Exceptions;

namespace Devices.Application.UseCases.UpdateDevice;

// Application use case responsible for fully updating an existing device
// Ensures required data is present before delegating changes to the Domain entity
public sealed class UpdateDeviceUseCase
{
    private readonly IDeviceRepository _repository;

    // Repository abstraction injected to maintain infrastructure independence
    public UpdateDeviceUseCase(IDeviceRepository repository)
    {
        _repository = repository;
    }

    // Executes the device update workflow
    public async Task<DeviceResponse> ExecuteAsync(UpdateDeviceCommand command)
    {
        // Retrieves the device or throws if it does not exist
        var device = await _repository.GetByIdAsync(command.Id)
            ?? throw new DomainException("Device not found.");

        // Ensures all required values are provided for a full update operation
        var name = command.Name ?? throw new DomainException("Name is required.");
        var brand = command.Brand ?? throw new DomainException("Brand is required.");
        var state = command.State ?? throw new DomainException("State is required.");

        // Delegates update logic and business validation to the Domain entity
        device.Update(name, brand, state);

        // Persists updated entity
        await _repository.UpdateAsync(device);

        // Maps updated entity to response DTO
        return DeviceResponse.FromEntity(device);
    }
}
