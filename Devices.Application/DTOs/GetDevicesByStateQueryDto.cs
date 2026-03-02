using Devices.Domain.Enums;

namespace Devices.Application.DTOs
{
    // DTO representing the query used to retrieve devices filtered by state
    // Encapsulates filtering criteria passed to the application layer
    public sealed class GetDevicesByStateQueryDto
    {
        // Device lifecycle state used as query filter
        public DeviceState State { get; init; }

        // Constructor initializes the query with the provided state
        public GetDevicesByStateQueryDto(DeviceState state)
        {
            State = state;
        }
    }
}
