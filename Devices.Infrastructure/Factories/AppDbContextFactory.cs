using Devices.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Devices.Infrastructure.Factories
{
    /// <summary>
    /// Factory responsible for creating an instance of AppDbContext
    /// during design-time operations.
    /// 
    /// Used exclusively by Entity Framework Core tools
    /// (e.g., migrations and database updates).
    /// </summary>
    public sealed class AppDbContextFactory
        : IDesignTimeDbContextFactory<AppDbContext>
    {
        /// <summary>
        /// Creates a configured instance of <see cref="AppDbContext"/>
        /// for EF Core CLI commands.
        /// 
        /// This method is executed when running commands such as:
        /// dotnet ef migrations add
        /// dotnet ef database update
        /// </summary>
        /// <param name="args">
        /// Command-line arguments passed by EF Core tools.
        /// </param>
        /// <returns>
        /// A configured AppDbContext instance.
        /// </returns>
        public AppDbContext CreateDbContext(string[] args)
        {
            // Builds DbContext configuration options
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            // Defines SQLite database provider and connection string
            // Used only during design-time execution
            optionsBuilder.UseSqlite("Data Source=devices.db");

            // Returns configured DbContext instance
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
