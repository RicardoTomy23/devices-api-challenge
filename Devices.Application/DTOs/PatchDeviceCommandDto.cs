using Devices.Domain.Enums;

namespace Devices.Application.DTOs
{
    /// <summary>
    /// DTO used for partial updates (PATCH) of a device.
    /// All properties are optional and only provided fields will be updated.
    /// The device Id is obtained from the endpoint route, not from the request payload.
    /// </summary>
    public sealed class PatchDeviceCommandDto
    {
        // Optional: updated device name
        public string? Name { get; init; }

        // Optional: updated device brand
        public string? Brand { get; init; }

        // Optional: updated device lifecycle state
        public DeviceState? State { get; init; }

        // Initializes a partial update command with optional values
        public PatchDeviceCommandDto(
            string? name = null,
            string? brand = null,
            DeviceState? state = null)
        {
            Name = name;
            Brand = brand;
            State = state;
        }
    }
}
