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
    /// Custom WebApplicationFactory used for Integration Tests.
    /// 
    /// Responsibilities:
    /// - Bootstraps the full API pipeline
    /// - Overrides runtime configuration
    /// - Replaces production database with in-memory SQLite
    /// - Ensures isolated and repeatable test execution
    /// </summary>
    public sealed class CustomWebApplicationFactory
        : WebApplicationFactory<Program>, IDisposable
    {
        /// <summary>
        /// Shared SQLite in-memory connection.
        /// Must remain open during test execution,
        /// otherwise database state is lost.
        /// </summary>
        private SqliteConnection? _connection;

        /// <summary>
        /// Creates a customized host for integration testing.
        /// Overrides environment, configuration and services.
        /// </summary>
        protected override IHost CreateHost(IHostBuilder builder)
        {
            // Defines custom runtime environment
            builder.UseEnvironment("IntegrationTests");

            /////////////////////////////////////////////////////////
            // Override application configuration in-memory
            /////////////////////////////////////////////////////////
            builder.ConfigureAppConfiguration((context, config) =>
            {
                var inMemorySettings = new Dictionary<string, string?>
                {
                    // SQLite in-memory database
                    ["ConnectionStrings:DefaultConnection"] = "DataSource=:memory:",

                    // Reduce logging noise during tests
                    ["Logging:LogLevel:Default"] = "Warning",
                    ["Logging:LogLevel:Microsoft"] = "Warning"
                };

                config.AddInMemoryCollection(inMemorySettings);
            });

            /////////////////////////////////////////////////////////
            // Replace infrastructure services
            /////////////////////////////////////////////////////////
            builder.ConfigureServices(services =>
            {
                // Remove original DbContext registration
                var descriptor = services
                    .SingleOrDefault(d =>
                        d.ServiceType == typeof(DbContextOptions<AppDbContext>));

                if (descriptor != null)
                    services.Remove(descriptor);

                /////////////////////////////////////////////////////////
                // Create persistent SQLite in-memory connection
                /////////////////////////////////////////////////////////
                _connection = new SqliteConnection("DataSource=:memory:");
                _connection.Open();

                /////////////////////////////////////////////////////////
                // Register DbContext using test database
                /////////////////////////////////////////////////////////
                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseSqlite(_connection);
                });

                /////////////////////////////////////////////////////////
                // Ensure database schema creation
                /////////////////////////////////////////////////////////
                var serviceProvider = services.BuildServiceProvider();

                using var scope = serviceProvider.CreateScope();
                var db = scope.ServiceProvider
                    .GetRequiredService<AppDbContext>();

                // Creates tables based on EF Core model
                db.Database.EnsureCreated();
            });

            return base.CreateHost(builder);
        }

        /// <summary>
        /// Disposes database connection after test execution.
        /// Prevents memory leaks and locked resources.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            _connection?.Dispose();
        }
    }
}
