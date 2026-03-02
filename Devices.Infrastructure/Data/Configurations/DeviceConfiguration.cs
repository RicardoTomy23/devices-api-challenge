using Devices.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Devices.Infrastructure.Data.Configurations
{
    /// <summary>
    /// Entity Framework Core configuration for the <see cref="Device"/> entity.
    /// Responsible for defining database mapping, constraints,
    /// and persistence rules for the Devices table.
    /// </summary>
    public sealed class DeviceConfiguration : IEntityTypeConfiguration<Device>
    {
        /// <summary>
        /// Configures the database schema mapping for the Device entity.
        /// </summary>
        /// <param name="builder">
        /// Entity type builder used to configure entity properties and constraints.
        /// </param>
        public void Configure(EntityTypeBuilder<Device> builder)
        {
            // Maps entity to database table
            builder.ToTable("Devices");

            // Defines primary key
            builder.HasKey(d => d.Id);

            // Configures Name column
            // - Required field
            // - Maximum length constraint
            builder.Property(d => d.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            // Configures Brand column
            // - Required field
            // - Maximum length constraint
            builder.Property(d => d.Brand)
                   .IsRequired()
                   .HasMaxLength(100);

            // Stores enum DeviceState as integer by default
            // Ensures state is always persisted
            builder.Property(d => d.State)
                   .IsRequired();

            // Creation timestamp
            // Immutable domain value (should never be updated)
            builder.Property(d => d.CreatedAt)
                   .IsRequired();
        }
    }
}
