using Devices.Domain.Enums;

namespace Devices.Application.DTOs
{
    /// <summary>
    /// DTO para atualização parcial (PATCH) de um dispositivo
    /// Todos os campos são opcionais.
    /// O Id será obtido da URL do endpoint, não do payload.
    /// </summary>
    public sealed class PatchDeviceCommandDto
    {
        //public Guid Id { get; init; }                   // Obrigatório para identificar o Device
        public string? Name { get; init; }             // Opcional: novo Name
        public string? Brand { get; init; }            // Opcional: novo Brand
        public DeviceState? State { get; init; }       // Opcional: novo State

        //public PatchDeviceCommandDto(Guid id, string? name = null, string? brand = null, DeviceState? state = null)
        public PatchDeviceCommandDto(string? name = null, string? brand = null, DeviceState? state = null)
        {
            //if (id == Guid.Empty)
            //    throw new ArgumentException("Id cannot be empty.", nameof(id));

            //Id = id;
            Name = name;
            Brand = brand;
            State = state;
        }
    }
}
