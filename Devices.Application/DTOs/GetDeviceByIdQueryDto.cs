using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Devices.Application.DTOs
{
    public sealed class GetDeviceByIdQueryDto
    {
        public Guid Id { get; init; }

        public GetDeviceByIdQueryDto(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Id cannot be empty", nameof(id));
            Id = id;
        }
    }
}
