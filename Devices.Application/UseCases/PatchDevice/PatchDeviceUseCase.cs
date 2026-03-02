using Devices.Application.DTOs;
using Devices.Application.Interfaces;
using Devices.Domain.Exceptions;

namespace Devices.Application.UseCases.PatchDevice
{
    // Application use case responsible for partially updating a device
    // Delegates business rule validation to the Domain entity
    public sealed class PatchDeviceUseCase
    {
        private readonly IDeviceRepository _repository;

        // Repository abstraction injected to maintain separation from infrastructure
        public PatchDeviceUseCase(IDeviceRepository repository)
        {
            _repository = repository;
        }

        // Executes the partial update workflow
        public async Task<DeviceResponse> ExecuteAsync(PatchDeviceCommand command)
        {
            // Retrieves the device or throws a domain exception if not found
            var device = await _repository.GetByIdAsync(command.Id)
                ?? throw new DomainException("Device not found.");

            // Applies partial updates through the Domain entity
            // Business validations are enforced internally by the entity
            device.Patch(command.Name, command.Brand, command.State);

            // Persists updated state
            await _repository.UpdateAsync(device);

            // Maps updated entity to response DTO
            return DeviceResponse.FromEntity(device);
        }
    }
}
