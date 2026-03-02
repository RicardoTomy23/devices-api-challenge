using Devices.Application.Interfaces;
using Devices.Domain.Exceptions;

namespace Devices.Application.UseCases.DeleteDevice
{
    // Application use case responsible for deleting a device
    // Coordinates validation, business rules, and persistence operations
    public sealed class DeleteDeviceUseCase
    {
        private readonly IDeviceRepository _repository;

        // Repository abstraction injected to maintain infrastructure independence
        public DeleteDeviceUseCase(IDeviceRepository repository)
        {
            _repository = repository;
        }

        // Executes the device deletion workflow
        public async Task ExecuteAsync(Guid id)
        {
            // Retrieves the device or throws 404 if it does not exist
            var device = await _repository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("Device not found.");

            // Business rule: devices currently in use cannot be deleted
            if (device.State == Domain.Enums.DeviceState.InUse)
                throw new ConflictException("In-use devices cannot be deleted.");

            // Removes the device from persistence
            await _repository.DeleteAsync(device);
        }
    }
}
