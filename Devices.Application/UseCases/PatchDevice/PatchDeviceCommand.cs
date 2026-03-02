using Devices.Domain.Enums;

namespace Devices.Application.UseCases.PatchDevice
{
    // Command representing a partial update operation for a device
    // Only provided properties will be modified
    public sealed class PatchDeviceCommand
    {
        // Unique identifier of the device to be updated
        public Guid Id { get; init; }

        // Optional updated device name
        public string? Name { get; init; }

        // Optional updated device brand
        public string? Brand { get; init; }

        // Optional updated device lifecycle state
        public DeviceState? State { get; init; }
    }
}
