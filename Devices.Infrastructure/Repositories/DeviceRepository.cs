using Devices.Application.Interfaces;
using Devices.Domain.Entities;
using Devices.Domain.Enums;
using Devices.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Devices.Infrastructure.Repositories
{
    public sealed class DeviceRepository : IDeviceRepository
    {
        private readonly AppDbContext _context;

        public DeviceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Device device)
        {
            await _context.Devices.AddAsync(device);
            await _context.SaveChangesAsync();
        }

        public async Task<Device?> GetByIdAsync(Guid id)
        {
            // Rastreado para edição
            return await _context.Devices.FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<IReadOnlyList<Device>> GetAllAsync()
        {
            return await _context.Devices.AsNoTracking().ToListAsync();
        }

        public async Task<IReadOnlyList<Device>> GetByBrandAsync(string brand)
        {
            return await _context.Devices
                .AsNoTracking()
                .Where(d => d.Brand.ToLower() == brand.ToLower())
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Device>> GetByStateAsync(DeviceState state)
        {
            return await _context.Devices
                .AsNoTracking()
                .Where(d => d.State == state)
                .ToListAsync();
        }

        public async Task UpdateAsync(Device device)
        {
            _context.Devices.Update(device);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Device device)
        {
            _context.Devices.Remove(device);
            await _context.SaveChangesAsync();
        }

        // Opcional: método flexível para filtros combinados
        public async Task<IReadOnlyList<Device>> GetByFilterAsync(string? brand = null, DeviceState? state = null)
        {
            var query = _context.Devices.AsQueryable();

            if (!string.IsNullOrWhiteSpace(brand))
                query = query.Where(d => d.Brand.ToLower() == brand.ToLower());

            if (state.HasValue)
                query = query.Where(d => d.State == state.Value);

            return await query.AsNoTracking().ToListAsync();
        }
    }
}
