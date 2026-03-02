using Devices.Domain.Entities;
using Devices.Domain.Enums;

namespace Devices.Application.Interfaces
{
    // Repository contract responsible for device persistence operations
    // Abstracts data access from the Application and Domain layers
    public interface IDeviceRepository
    {
        // Persists a new device entity
        Task AddAsync(Device device);

        // Retrieves a device by its unique identifier
        Task<Device?> GetByIdAsync(Guid id);

        // Retrieves all registered devices
        Task<IReadOnlyList<Device>> GetAllAsync();

        // Retrieves devices filtered by brand
        Task<IReadOnlyList<Device>> GetByBrandAsync(string brand);

        // Retrieves devices filtered by lifecycle state
        Task<IReadOnlyList<Device>> GetByStateAsync(DeviceState state);

        // Updates an existing device entity
        Task UpdateAsync(Device device);

        // Removes a device entity from persistence
        Task DeleteAsync(Device device);
    }
}
