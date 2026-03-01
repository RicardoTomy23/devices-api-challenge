using Devices.Application.DTOs;
using Devices.Application.Interfaces;
using Devices.Domain.Exceptions;

namespace Devices.Application.UseCases.PatchDevice
{
    public sealed class PatchDeviceUseCase
    {
        private readonly IDeviceRepository _repository;

        public PatchDeviceUseCase(IDeviceRepository repository)
        {
            _repository = repository;
        }

        public async Task<DeviceResponse> ExecuteAsync(PatchDeviceCommand command)
        {
            var device = await _repository.GetByIdAsync(command.Id)
                ?? throw new DomainException("Device not found.");

            // Chama o Patch da Entity (já aplica validações de negócio)
            device.Patch(command.Name, command.Brand, command.State);

            await _repository.UpdateAsync(device);

            return DeviceResponse.FromEntity(device);
        }
    }
}
