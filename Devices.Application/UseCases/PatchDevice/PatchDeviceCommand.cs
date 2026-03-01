using Devices.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Devices.Application.UseCases.PatchDevice
{
    public sealed class PatchDeviceCommand
    {
        public Guid Id { get; init; }
        public string? Name { get; init; }   // opcional
        public string? Brand { get; init; }  // opcional
        public DeviceState? State { get; init; } // opcional
    }
}
