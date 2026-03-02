using Devices.Domain.Entities;
using Devices.Domain.Enums;

namespace Devices.Application.DTOs;

// Response DTO exposed to API consumers
// Represents a read-only projection of the Device domain entity
public sealed class DeviceResponse
{
    // Unique identifier of the device
    public Guid Id { get; init; }

    // Device name
    public string Name { get; init; } = null!;

    // Device brand
    public string Brand { get; init; } = null!;

    // Current lifecycle state of the device
    public DeviceState State { get; init; }

    // Timestamp indicating when the device was created
    public DateTime CreatedAt { get; init; }

    // Factory method responsible for mapping a Domain Entity to a Response DTO
    // Keeps mapping logic centralized and avoids exposing domain models externally
    public static DeviceResponse FromEntity(Device device)
    {
        return new DeviceResponse
        {
            Id = device.Id,
            Name = device.Name,
            Brand = device.Brand,
            State = device.State,
            CreatedAt = device.CreatedAt
        };
    }
}
