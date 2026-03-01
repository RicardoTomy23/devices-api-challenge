using Devices.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Linq;

namespace Devices.Api.IntegrationTests.Infrastructure
{
    public sealed class CustomWebApplicationFactory
        : WebApplicationFactory<Program>
    {
        private SqliteConnection? _connection;

        protected override IHost CreateHost(IHostBuilder builder)
        {
            builder.UseEnvironment("IntegrationTests");

            builder.ConfigureServices(services =>
            {
                /////////////////////////////////////////////////////////
                // Remove DbContext original da API
                /////////////////////////////////////////////////////////
                var descriptor = services
                    .SingleOrDefault(d =>
                        d.ServiceType == typeof(DbContextOptions<AppDbContext>));

                if (descriptor != null)
                    services.Remove(descriptor);

                /////////////////////////////////////////////////////////
                // Mantém UMA conexão SQLite aberta
                /////////////////////////////////////////////////////////
                _connection = new SqliteConnection("DataSource=:memory:");
                _connection.Open();

                /////////////////////////////////////////////////////////
                // Registra DbContext usando mesma conexão
                /////////////////////////////////////////////////////////
                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseSqlite(_connection);
                });

                /////////////////////////////////////////////////////////
                // Cria banco corretamente
                /////////////////////////////////////////////////////////
                var sp = services.BuildServiceProvider();

                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider
                    .GetRequiredService<AppDbContext>();

                db.Database.EnsureCreated();
            });

            return base.CreateHost(builder);
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            _connection?.Dispose();
        }
    }
}
