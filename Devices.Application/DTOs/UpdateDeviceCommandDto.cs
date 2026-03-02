using Devices.Domain.Enums;

namespace Devices.Application.DTOs
{
    // DTO representing the data required to fully update a device
    // Used in update operations where device properties may be replaced
    public sealed class UpdateDeviceCommandDto
    {
        // Updated device name
        public string? Name { get; init; }

        // Updated device brand
        public string? Brand { get; init; }

        // Updated device lifecycle state
        public DeviceState? State { get; init; }
    }
}
