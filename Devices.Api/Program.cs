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

// Controllers
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // mantém PascalCase dos enums
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(namingPolicy: null));
    });

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<IDeviceRepository, DeviceRepository>();

// Use Cases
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

// Middleware global de tratamento de exceções (captura DomainException, ConflictException, etc.)
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.Run();

public partial class Program { }