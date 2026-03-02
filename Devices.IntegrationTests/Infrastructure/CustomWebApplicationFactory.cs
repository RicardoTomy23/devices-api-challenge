using Devices.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Linq;
using System.Collections.Generic;

namespace Devices.IntegrationTests.Infrastructure
{
    /// <summary>
    /// Custom WebApplicationFactory for Integration Tests.
    /// Uses an in-memory SQLite database and overrides configuration
    /// to avoid dependency on appsettings.IntegrationTests.json.
    /// </summary>
    public sealed class CustomWebApplicationFactory
        : WebApplicationFactory<Program>, IDisposable
    {
        private SqliteConnection? _connection;

        protected override IHost CreateHost(IHostBuilder builder)
        {
            // Use a custom environment name (can be anything, not dependent on file)
            builder.UseEnvironment("IntegrationTests");

            // Override configuration in memory (no appsettings file needed)
            builder.ConfigureAppConfiguration((context, config) =>
            {
                var inMemorySettings = new Dictionary<string, string?>
                {
                    // EF Core connection string points to SQLite in-memory
                    ["ConnectionStrings:DefaultConnection"] = "DataSource=:memory:",
                    // Logging can be minimal for integration tests
                    ["Logging:LogLevel:Default"] = "Warning",
                    ["Logging:LogLevel:Microsoft"] = "Warning"
                };

                config.AddInMemoryCollection(inMemorySettings);
            });

            builder.ConfigureServices(services =>
            {
                /////////////////////////////////////////////////////////
                // Remove the original AppDbContext registration
                /////////////////////////////////////////////////////////
                var descriptor = services
                    .SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));

                if (descriptor != null)
                    services.Remove(descriptor);

                /////////////////////////////////////////////////////////
                // Create and open a single SQLite in-memory connection
                /////////////////////////////////////////////////////////
                _connection = new SqliteConnection("DataSource=:memory:");
                _connection.Open();

                /////////////////////////////////////////////////////////
                // Register AppDbContext to use the in-memory connection
                /////////////////////////////////////////////////////////
                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseSqlite(_connection);
                });

                /////////////////////////////////////////////////////////
                // Ensure the database is created before tests run
                /////////////////////////////////////////////////////////
                var sp = services.BuildServiceProvider();

                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                // Ensure database exists
                db.Database.EnsureCreated();
            });

            return base.CreateHost(builder);
        }

        /// <summary>
        /// Dispose the SQLite connection when the factory is disposed
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            _connection?.Dispose();
        }
    }
}
