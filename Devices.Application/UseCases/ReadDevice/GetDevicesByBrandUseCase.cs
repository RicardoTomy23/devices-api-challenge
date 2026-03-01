using Devices.Application.DTOs;
using Devices.Application.Interfaces;

namespace Devices.Application.UseCases.ReadDevice
{
    public sealed class GetDevicesByBrandUseCase
    {
        private readonly IDeviceRepository _repository;

        public GetDevicesByBrandUseCase(IDeviceRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<DeviceResponse>> ExecuteAsync(string brand)
        {
            var devices = await _repository.GetByBrandAsync(brand);
            return devices.Select(DeviceResponse.FromEntity).ToList();
        }
    }
}