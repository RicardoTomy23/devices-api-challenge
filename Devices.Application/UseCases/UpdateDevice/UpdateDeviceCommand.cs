using Devices.Domain.Enums;

namespace Devices.Application.UseCases.UpdateDevice;

// Command representing the intent to update an existing device
// Immutable structure carrying updated values to the use case
public sealed record UpdateDeviceCommand(
    Guid Id,            // Unique identifier of the device to be updated
    string? Name,       // Optional updated device name
    string? Brand,      // Optional updated device brand
    DeviceState? State  // Optional updated device lifecycle state
);
