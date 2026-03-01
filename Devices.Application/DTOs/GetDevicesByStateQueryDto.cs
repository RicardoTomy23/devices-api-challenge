using Devices.Domain.Enums;

namespace Devices.Application.DTOs
{
    public sealed class GetDevicesByStateQueryDto
    {
        public DeviceState State { get; init; }

        public GetDevicesByStateQueryDto(DeviceState state)
        {
            State = state;
        }
    }
}