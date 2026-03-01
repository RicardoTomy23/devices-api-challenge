using Devices.Application.DTOs;
using Devices.Application.Interfaces;

namespace Devices.Application.UseCases.ReadDevice
{
    public sealed class GetAllDevicesUseCase
    {
        private readonly IDeviceRepository _repository;

        public GetAllDevicesUseCase(IDeviceRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<DeviceResponse>> ExecuteAsync()
        {
            var devices = await _repository.GetAllAsync();
            return devices.Select(DeviceResponse.FromEntity).ToList();
        }
    }
}