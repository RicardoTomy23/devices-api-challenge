namespace Devices.Application.UseCases.CreateDevice;

public sealed record CreateDeviceCommand(
    string Name,
    string Brand
);
