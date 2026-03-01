using Devices.Domain.Enums;
using Devices.Domain.Exceptions;

namespace Devices.Domain.Entities;

public class Device
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Brand { get; private set; }
    public DeviceState State { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // EF Core
    protected Device()
    {
        Name = null!;
        Brand = null!;
    }

    private Device(string name, string brand)
    {
        Id = Guid.NewGuid();
        Name = name;
        Brand = brand;
        State = DeviceState.Available;
        CreatedAt = DateTime.UtcNow;
    }

    // Fábrica para criar novo dispositivo
    public static Device Create(string name, string brand)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Device name cannot be empty.");

        if (string.IsNullOrWhiteSpace(brand))
            throw new DomainException("Device brand cannot be empty.");

        return new Device(name, brand);
    }

    // Atualização parcial (PATCH)
    public void Patch(string? name = null, string? brand = null, DeviceState? state = null)
    {
        // Regras de negócio: Name e Brand não podem ser alterados se InUse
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

        if (state.HasValue)
            State = state.Value;
    }

    // Atualização completa (PUT)
    public void Update(string name, string brand, DeviceState state)
    {
        // Regras de negócio: Name e Brand não podem ser alterados se InUse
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
        // CreatedAt não pode ser alterado nunca!
    }

    // Validação para deletar dispositivo
    public void EnsureCanBeDeleted()
    {
        if (State == DeviceState.InUse)
            throw new DomainException("In-use devices cannot be deleted.");
    }
}