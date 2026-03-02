using Devices.Domain.Enums;
using Devices.Domain.Exceptions;

namespace Devices.Domain.Entities;

// Aggregate Root representing a physical or logical device
// Responsible for enforcing all business invariants related to Device lifecycle
public class Device
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Brand { get; private set; }
    public DeviceState State { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Required by EF Core for materialization
    // Prevents invalid instantiation outside ORM context
    protected Device()
    {
        Name = null!;
        Brand = null!;
    }

    // Private constructor guarantees controlled creation via factory
    private Device(string name, string brand)
    {
        Id = Guid.NewGuid();
        Name = name;
        Brand = brand;
        State = DeviceState.Available;
        CreatedAt = DateTime.UtcNow;
    }

    // Factory method responsible for enforcing creation invariants
    public static Device Create(string name, string brand)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Device name cannot be empty.");

        if (string.IsNullOrWhiteSpace(brand))
            throw new DomainException("Device brand cannot be empty.");

        return new Device(name, brand);
    }

    // Partial update (PATCH semantics)
    // Updates only provided fields while preserving domain rules
    public void Patch(string? name = null, string? brand = null, DeviceState? state = null)
    {
        // Business rule:
        // Devices currently in use cannot change identity attributes
        if (State == DeviceState.InUse &&
            (name is not null || brand is not null))
        {
            throw new DomainException(
                "Name and brand cannot be updated when the device is in use.");
        }

        if (name is not null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Device name cannot be empty.");

            Name = name;
        }

        if (brand is not null)
        {
            if (string.IsNullOrWhiteSpace(brand))
                throw new DomainException("Device brand cannot be empty.");

            Brand = brand;
        }

        // State transition allowed independently
        if (state.HasValue)
            State = state.Value;
    }

    // Full update (PUT semantics)
    // Replaces device mutable attributes while preserving invariants
    public void Update(string name, string brand, DeviceState state)
    {
        // Business rule:
        // Identity attributes cannot change while device is in active use
        if (State == DeviceState.InUse &&
            (Name != name || Brand != brand))
        {
            throw new DomainException(
                "Name and brand cannot be updated when the device is in use.");
        }

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Device name cannot be empty.");

        if (string.IsNullOrWhiteSpace(brand))
            throw new DomainException("Device brand cannot be empty.");

        Name = name;
        Brand = brand;
        State = state;

        // CreatedAt is immutable by design
    }

    // Validates whether the device can be safely deleted
    // Protects system consistency from removing active resources
    public void EnsureCanBeDeleted()
    {
        if (State == DeviceState.InUse)
            throw new DomainException("In-use devices cannot be deleted.");
    }
}
