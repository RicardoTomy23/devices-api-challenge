using Devices.Infrastructure.Data;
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
    /// Replaces production infrastructure with an in-memory SQLite database.
    /// </summary>
    public sealed class CustomWebApplicationFactory
        : WebApplicationFactory<Program>, IDisposable
    {
        /// <summary>
        /// Shared SQLite in-memory connection.
        /// The database exists while this connection remains open.
        /// </summary>
        private SqliteConnection? _connection;

        /// <summary>
        /// Prevents database initialization from running multiple times.
        /// </summary>
        private bool _databaseInitialized;

        protected override IHost CreateHost(IHostBuilder builder)
        {
            builder.UseEnvironment("IntegrationTests");

            /////////////////////////////////////////////////////////
            // Override configuration
            /////////////////////////////////////////////////////////
            builder.ConfigureAppConfiguration(config =>
            {
                var settings = new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = "DataSource=:memory:",
                    ["Logging:LogLevel:Default"] = "Warning",
                    ["Logging:LogLevel:Microsoft"] = "Warning"
                };

                config.AddInMemoryCollection(settings);
            });

            /////////////////////////////////////////////////////////
            // Replace services
            /////////////////////////////////////////////////////////
            builder.ConfigureServices(services =>
            {
                // Remove existing DbContext registration
                var descriptor = services
                    .SingleOrDefault(d =>
                        d.ServiceType == typeof(DbContextOptions<AppDbContext>));

                if (descriptor != null)
                    services.Remove(descriptor);

                /////////////////////////////////////////////////////////
                // Create ONE shared SQLite connection
                /////////////////////////////////////////////////////////
                if (_connection == null)
                {
                    _connection = new SqliteConnection("DataSource=:memory:");
                    _connection.Open();
                }

                /////////////////////////////////////////////////////////
                // Register DbContext
                /////////////////////////////////////////////////////////
                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseSqlite(_connection);
                });

                /////////////////////////////////////////////////////////
                // Build provider and initialize DB ONCE
                /////////////////////////////////////////////////////////
                var sp = services.BuildServiceProvider();

                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider
                    .GetRequiredService<AppDbContext>();

                if (!_databaseInitialized)
                {
                    db.Database.EnsureDeleted();
                    db.Database.EnsureCreated();

                    _databaseInitialized = true;
                }
            });

            return base.CreateHost(builder);
        }

        /// <summary>
        /// Dispose SQLite connection after all tests.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            _connection?.Dispose();
        }
    }
}
