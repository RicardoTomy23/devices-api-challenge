using Devices.Domain.Entities;
using Devices.Domain.Enums;

namespace Devices.Application.DTOs;

public sealed class DeviceResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public string Brand { get; init; } = null!;
    public DeviceState State { get; init; }
    public DateTime CreatedAt { get; init; }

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