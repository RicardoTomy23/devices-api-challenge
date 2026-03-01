using Devices.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Linq;

namespace Devices.Api.IntegrationTests.Infrastructure
{
    public sealed class CustomWebApplicationFactory
        : WebApplicationFactory<Program>
    {
        protected override IHost CreateHost(IHostBuilder builder)
        {
            builder.UseEnvironment("IntegrationTests");

            builder.ConfigureServices(services =>
            {
                // Remove o AppDbContext registrado pela API
                var dbContextDescriptor = services
                    .SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));

                if (dbContextDescriptor != null)
                {
                    services.Remove(dbContextDescriptor);
                }

                // Registra AppDbContext usando SQLite InMemory
                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseSqlite("Data Source=:memory:");
                });

                // Cria o banco e aplica o modelo
                var serviceProvider = services.BuildServiceProvider();

                using var scope = serviceProvider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                db.Database.OpenConnection();
                db.Database.EnsureCreated();
            });

            return base.CreateHost(builder);
        }
    }
}
