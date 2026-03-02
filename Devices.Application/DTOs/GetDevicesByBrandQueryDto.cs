using System;

namespace Devices.Application.DTOs
{
    // DTO representing the query used to retrieve devices filtered by brand
    // Ensures valid filtering criteria before reaching the application logic
    public sealed class GetDevicesByBrandQueryDto
    {
        // Brand name used as filtering parameter
        public string Brand { get; init; }

        // Constructor validates input to prevent invalid queries
        public GetDevicesByBrandQueryDto(string brand)
        {
            // Avoids processing requests with null, empty, or whitespace values
            if (string.IsNullOrWhiteSpace(brand))
                throw new ArgumentException("Brand cannot be empty.", nameof(brand));

            Brand = brand;
        }
    }
}
