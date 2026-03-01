using Devices.Application.DTOs;
using Devices.Application.Interfaces;
using Devices.Domain.Enums;

namespace Devices.Application.UseCases.ReadDevice
{
    public sealed class GetDevicesByStateUseCase
    {
        private readonly IDeviceRepository _repository;

        public GetDevicesByStateUseCase(IDeviceRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<DeviceResponse>> ExecuteAsync(DeviceState state)
        {
            var devices = await _repository.GetByStateAsync(state);
            return devices.Select(DeviceResponse.FromEntity).ToList();
        }
    }
}