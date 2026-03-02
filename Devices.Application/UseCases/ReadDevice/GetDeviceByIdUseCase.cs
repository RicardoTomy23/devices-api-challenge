using Devices.Application.DTOs;
using Devices.Application.Interfaces;
using Devices.Domain.Exceptions;

namespace Devices.Application.UseCases.ReadDevice
{
    // Application use case responsible for retrieving a device by its identifier
    // Ensures existence validation before returning data
    public sealed class GetDeviceByIdUseCase
    {
        private readonly IDeviceRepository _repository;

        // Repository abstraction injected to decouple persistence concerns
        public GetDeviceByIdUseCase(IDeviceRepository repository)
        {
            _repository = repository;
        }

        // Executes the query to retrieve a single device
        public async Task<DeviceResponse> ExecuteAsync(Guid id)
        {
            // Retrieves the device or throws a domain exception if not found
            var device = await _repository.GetByIdAsync(id)
                ?? throw new DomainException("Device not found.");

            // Maps domain entity to response DTO
            return DeviceResponse.FromEntity(device);
        }
    }
}
