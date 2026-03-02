using Devices.Application.DTOs;
using Devices.Application.Interfaces;

namespace Devices.Application.UseCases.ReadDevice
{
    // Application use case responsible for retrieving all devices
    // Handles data retrieval and mapping to response models
    public sealed class GetAllDevicesUseCase
    {
        private readonly IDeviceRepository _repository;

        // Repository abstraction injected to decouple persistence from application logic
        public GetAllDevicesUseCase(IDeviceRepository repository)
        {
            _repository = repository;
        }

        // Executes the query to retrieve all devices
        public async Task<IReadOnlyList<DeviceResponse>> ExecuteAsync()
        {
            // Retrieves domain entities from persistence layer
            var devices = await _repository.GetAllAsync();

            // Maps domain entities to response DTOs
            return devices
                .Select(DeviceResponse.FromEntity)
                .ToList();
        }
    }
}
