using Devices.Application.DTOs;
using Devices.Application.Interfaces;
using Devices.Domain.Enums;

namespace Devices.Application.UseCases.ReadDevice
{
    // Application use case responsible for retrieving devices filtered by lifecycle state
    // Handles query orchestration and response mapping
    public sealed class GetDevicesByStateUseCase
    {
        private readonly IDeviceRepository _repository;

        // Repository abstraction injected to decouple persistence implementation
        public GetDevicesByStateUseCase(IDeviceRepository repository)
        {
            _repository = repository;
        }

        // Executes the query to retrieve devices by state
        public async Task<IReadOnlyList<DeviceResponse>> ExecuteAsync(DeviceState state)
        {
            // Retrieves filtered devices from persistence layer
            var devices = await _repository.GetByStateAsync(state);

            // Maps domain entities to response DTOs
            return devices
                .Select(DeviceResponse.FromEntity)
                .ToList();
        }
    }
}
