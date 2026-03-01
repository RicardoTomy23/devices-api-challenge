using Devices.Domain.Enums;

namespace Devices.Application.UseCases.UpdateDevice;

public sealed record UpdateDeviceCommand(
    Guid Id,
    string? Name,
    string? Brand,
    DeviceState? State
);
