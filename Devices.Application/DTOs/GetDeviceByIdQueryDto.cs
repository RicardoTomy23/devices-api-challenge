using System;

namespace Devices.Application.DTOs
{
    // DTO representing the query required to retrieve a device by its identifier
    // Ensures only valid requests reach the application layer
    public sealed class GetDeviceByIdQueryDto
    {
        // Unique identifier of the requested device
        public Guid Id { get; init; }

        // Constructor enforces validation at creation time
        public GetDeviceByIdQueryDto(Guid id)
        {
            // Prevents execution of queries with invalid identifiers
            if (id == Guid.Empty)
                throw new ArgumentException("Id cannot be empty", nameof(id));

            Id = id;
        }
    }
}
