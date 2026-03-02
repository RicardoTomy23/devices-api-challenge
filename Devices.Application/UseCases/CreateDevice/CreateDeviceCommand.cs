namespace Devices.Application.UseCases.CreateDevice;

// Command representing the intent to create a new device
// Immutable data structure used by the CreateDevice use case
public sealed record CreateDeviceCommand(
    string Name,   // Name of the device to be created
    string Brand   // Brand associated with the device
);
