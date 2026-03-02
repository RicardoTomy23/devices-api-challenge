using System;

namespace Devices.Application.DTOs
{
    // DTO representing the command required to delete a device
    // Encapsulates validation logic to guarantee a valid identifier
    public sealed class DeleteDeviceCommandDto
    {
        // Unique identifier of the device to be deleted
        public Guid Id { get; init; }

        // Constructor ensures the DTO is always created with a valid Id
        public DeleteDeviceCommandDto(Guid id)
        {
            // Prevents invalid operations caused by empty identifiers
            if (id == Guid.Empty)
                throw new ArgumentException("Id cannot be empty.", nameof(id));

            Id = id;
        }
    }
}
