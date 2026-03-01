using Devices.Application.DTOs;
using Devices.Application.Interfaces;
using Devices.Domain.Entities;

namespace Devices.Application.UseCases.CreateDevice;

public sealed class CreateDeviceUseCase
{
    private readonly IDeviceRepository _repository;

    public CreateDeviceUseCase(IDeviceRepository repository)
    {
        _repository = repository;
    }

    public async Task<DeviceResponse> ExecuteAsync(CreateDeviceCommand command)
    {
        var device = Device.Create(command.Name, command.Brand);

        await _repository.AddAsync(device);

        return DeviceResponse.FromEntity(device);
    }
}