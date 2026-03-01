namespace Devices.Application.DTOs
{
    public sealed class CreateDeviceCommandDto
    {
        public string Name { get; init; } = string.Empty;
        public string Brand { get; init; } = string.Empty;
    }
}
