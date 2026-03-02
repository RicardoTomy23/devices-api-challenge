using Devices.Application.DTOs;
using Devices.Application.Interfaces;
using Devices.Domain.Exceptions; // <-- DomainException

namespace Devices.Application.UseCases.ReadDevice
{
    public sealed class GetDeviceByIdUseCase
    {
        private readonly IDeviceRepository _repository;

        public GetDeviceByIdUseCase(IDeviceRepository repository)
        {
            _repository = repository;
        }

        public async Task<DeviceResponse> ExecuteAsync(Guid id)
        {
            var device = await _repository.GetByIdAsync(id)
                ?? throw new DomainException("Device not found.");

            return DeviceResponse.FromEntity(device);
        }
    }
}