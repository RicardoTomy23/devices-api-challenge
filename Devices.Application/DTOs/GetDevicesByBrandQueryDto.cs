using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Devices.Application.DTOs
{
    public sealed class GetDevicesByBrandQueryDto
    {
        public string Brand { get; init; }

        public GetDevicesByBrandQueryDto(string brand)
        {
            if (string.IsNullOrWhiteSpace(brand))
                throw new ArgumentException("Brand cannot be empty.", nameof(brand));

            Brand = brand;
        }
    }
}
