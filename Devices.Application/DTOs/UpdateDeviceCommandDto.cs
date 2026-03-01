using Devices.Domain.Enums;

namespace Devices.Application.DTOs
{
    public sealed class UpdateDeviceCommandDto
    {
        public string? Name { get; init; }
        public string? Brand { get; init; }
        public DeviceState? State { get; init; }
    }
}
