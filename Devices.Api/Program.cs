using Devices.Application.Interfaces;
using Devices.Application.UseCases.CreateDevice;
using Devices.Application.UseCases.UpdateDevice;
using Devices.Application.UseCases.PatchDevice;
using Devices.Application.UseCases.ReadDevice;
using Devices.Application.UseCases.DeleteDevice;
using Devices.Infrastructure.Data;
using Devices.Infrastructure.Repositories;
using Devices.Api.Middlewares;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

/////////////////////////////////////////////////////////
// Controllers configuration
/////////////////////////////////////////////////////////

// Registers controllers and configures JSON serialization behavior
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Keeps enum serialization in PascalCase instead of camelCase
        options.JsonSerializerOptions.Converters
            .Add(new JsonStringEnumConverter(namingPolicy: null));
    });

/////////////////////////////////////////////////////////
// Swagger / OpenAPI configuration
/////////////////////////////////////////////////////////

// Enables endpoint discovery and API documentation generation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

/////////////////////////////////////////////////////////
// Database configuration
/////////////////////////////////////////////////////////

// Registers DbContext using SQLite provider
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

/////////////////////////////////////////////////////////
// Dependency Injection - Infrastructure Layer
/////////////////////////////////////////////////////////

// Repository abstraction mapped to its concrete implementation
builder.Services.AddScoped<IDeviceRepository, DeviceRepository>();

/////////////////////////////////////////////////////////
// Dependency Injection - Application Use Cases
/////////////////////////////////////////////////////////

// Registers application use cases following Clean Architecture principles
builder.Services.AddScoped<CreateDeviceUseCase>();
builder.Services.AddScoped<UpdateDeviceUseCase>();
builder.Services.AddScoped<PatchDeviceUseCase>();
builder.Services.AddScoped<GetDeviceByIdUseCase>();
builder.Services.AddScoped<GetAllDevicesUseCase>();
builder.Services.AddScoped<GetDevicesByBrandUseCase>();
builder.Services.AddScoped<GetDevicesByStateUseCase>();
builder.Services.AddScoped<DeleteDeviceUseCase>();

var app = builder.Build();

/////////////////////////////////////////////////////////
// HTTP Request Pipeline
/////////////////////////////////////////////////////////

// Global exception handling middleware
// Ensures consistent error responses across the API
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Enables Swagger UI only in Development environment
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Enforces HTTPS requests
app.UseHttpsRedirection();

app.UseAuthorization();

// Maps controller endpoints
app.MapControllers();

/////////////////////////////////////////////////////////
// Database migration on startup
/////////////////////////////////////////////////////////

// Automatically applies pending EF Core migrations at application startup.
// Skipped during Integration Tests because the test host manages
// database creation and lifecycle using an in-memory SQLite instance.
if (!app.Environment.IsEnvironment("IntegrationTests"))
{
    using var scope = app.Services.CreateScope();

    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    db.Database.Migrate();
}

app.Run();

// Required for integration testing support
public partial class Program { }
