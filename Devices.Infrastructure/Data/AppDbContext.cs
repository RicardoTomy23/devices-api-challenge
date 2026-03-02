using Devices.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Devices.Infrastructure.Data
{
    /// <summary>
    /// Application database context responsible for managing
    /// entity persistence and database connections.
    /// 
    /// Acts as the Unit of Work for EF Core.
    /// </summary>
    public sealed class AppDbContext : DbContext
    {
        /// <summary>
        /// Represents the Devices table in the database.
        /// Provides querying and persistence operations for Device entities.
        /// </summary>
        public DbSet<Device> Devices => Set<Device>();

        /// <summary>
        /// Initializes a new instance of <see cref="AppDbContext"/>.
        /// </summary>
        /// <param name="options">
        /// Database configuration options injected via Dependency Injection.
        /// </param>
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Configures entity mappings and model behavior.
        /// Automatically applies all IEntityTypeConfiguration
        /// implementations found in the Infrastructure assembly.
        /// </summary>
        /// <param name="modelBuilder">
        /// Builder used to construct the EF Core model.
        /// </param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Automatically loads all entity configurations
            // such as DeviceConfiguration
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
