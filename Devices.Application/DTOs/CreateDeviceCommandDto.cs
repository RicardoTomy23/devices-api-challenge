namespace Devices.Application.DTOs
{
    // DTO used to carry data required to create a new device
    // Acts as an input contract between the API layer and Application layer
    public sealed class CreateDeviceCommandDto
    {
        // Device name provided during creation
        public string Name { get; init; } = string.Empty;

        // Device brand provided during creation
        public string Brand { get; init; } = string.Empty;
    }
}