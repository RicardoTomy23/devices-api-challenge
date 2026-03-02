using Devices.Application.DTOs;
using Devices.Application.Interfaces;

namespace Devices.Application.UseCases.ReadDevice
{
    // Application use case responsible for retrieving devices filtered by brand
    // Coordinates data retrieval and response mapping
    public sealed class GetDevicesByBrandUseCase
    {
        private readonly IDeviceRepository _repository;

        // Repository abstraction injected to maintain persistence independence
        public GetDevicesByBrandUseCase(IDeviceRepository repository)
        {
            _repository = repository;
        }

        // Executes the query to retrieve devices by brand
        public async Task<IReadOnlyList<DeviceResponse>> ExecuteAsync(string brand)
        {
            // Retrieves filtered devices from persistence layer
            var devices = await _repository.GetByBrandAsync(brand);

            // Maps domain entities to response DTOs
            return devices
                .Select(DeviceResponse.FromEntity)
                .ToList();
        }
    }
}
