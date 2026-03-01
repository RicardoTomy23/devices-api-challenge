using Devices.Application.DTOs;
using Devices.Application.Interfaces;
using Devices.Domain.Exceptions;

namespace Devices.Application.UseCases.UpdateDevice;

public sealed class UpdateDeviceUseCase
{
    private readonly IDeviceRepository _repository;

    public UpdateDeviceUseCase(IDeviceRepository repository)
    {
        _repository = repository;
    }

    public async Task<DeviceResponse> ExecuteAsync(UpdateDeviceCommand command)
    {
        var device = await _repository.GetByIdAsync(command.Id)
            ?? throw new DomainException("Device not found.");

        // Garantindo que nenhum valor seja null
        var name = command.Name ?? throw new DomainException("Name is required.");
        var brand = command.Brand ?? throw new DomainException("Brand is required.");
        var state = command.State ?? throw new DomainException("State is required.");

        // Chama Update com tipos corretos
        device.Update(name, brand, state);

        await _repository.UpdateAsync(device);

        return DeviceResponse.FromEntity(device);
    }
}
