using Devices.Application.Interfaces;
using Devices.Domain.Entities;
using Devices.Domain.Enums;
using Devices.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Devices.Infrastructure.Repositories
{
    /// <summary>
    /// Repository responsible for data persistence and retrieval
    /// of Device entities using Entity Framework Core.
    /// </summary>
    public sealed class DeviceRepository : IDeviceRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Injects database context dependency.
        /// </summary>
        public DeviceRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Adds a new device to the database.
        /// </summary>
        public async Task AddAsync(Device device)
        {
            await _context.Devices.AddAsync(device);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Retrieves a device by its identifier.
        /// Entity is tracked to allow updates.
        /// </summary>
        public async Task<Device?> GetByIdAsync(Guid id)
        {
            return await _context.Devices
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        /// <summary>
        /// Retrieves all devices without tracking
        /// for read-only performance optimization.
        /// </summary>
        public async Task<IReadOnlyList<Device>> GetAllAsync()
        {
            return await _context.Devices
                .AsNoTracking()
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves devices filtered by brand.
        /// Case-insensitive comparison.
        /// </summary>
        public async Task<IReadOnlyList<Device>> GetByBrandAsync(string brand)
        {
            return await _context.Devices
                .AsNoTracking()
                .Where(d => d.Brand.ToLower() == brand.ToLower())
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves devices filtered by state.
        /// </summary>
        public async Task<IReadOnlyList<Device>> GetByStateAsync(DeviceState state)
        {
            return await _context.Devices
                .AsNoTracking()
                .Where(d => d.State == state)
                .ToListAsync();
        }

        /// <summary>
        /// Updates an existing device.
        /// </summary>
        public async Task UpdateAsync(Device device)
        {
            _context.Devices.Update(device);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Removes a device from the database.
        /// </summary>
        public async Task DeleteAsync(Device device)
        {
            _context.Devices.Remove(device);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Retrieves devices using optional combined filters.
        /// Allows querying by brand, state, or both.
        /// </summary>
        public async Task<IReadOnlyList<Device>> GetByFilterAsync(
            string? brand = null,
            DeviceState? state = null)
        {
            var query = _context.Devices.AsQueryable();

            // Applies brand filter if provided
            if (!string.IsNullOrWhiteSpace(brand))
                query = query.Where(d =>
                    d.Brand.ToLower() == brand.ToLower());

            // Applies state filter if provided
            if (state.HasValue)
                query = query.Where(d =>
                    d.State == state.Value);

            return await query
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
