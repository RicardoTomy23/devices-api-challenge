using Devices.Application.Interfaces;
using Devices.Domain.Exceptions;

namespace Devices.Application.UseCases.DeleteDevice
{
    public sealed class DeleteDeviceUseCase
    {
        private readonly IDeviceRepository _repository;

        public DeleteDeviceUseCase(IDeviceRepository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(Guid id)
        {
            // 404 se não encontrado
            var device = await _repository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("Device not found.");

            // 409 se estiver in-use
            if (device.State == Domain.Enums.DeviceState.InUse)
                throw new ConflictException("In-use devices cannot be deleted.");

            await _repository.DeleteAsync(device);
        }
    }
}
