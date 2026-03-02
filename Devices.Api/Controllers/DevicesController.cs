using Devices.Application.DTOs;
using Devices.Application.UseCases.CreateDevice;
using Devices.Application.UseCases.ReadDevice;
using Devices.Application.UseCases.UpdateDevice;
using Devices.Application.UseCases.DeleteDevice;
using Devices.Application.UseCases.PatchDevice;
using Devices.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Devices.Api.Controllers;

[ApiController]
[Route("api/devices")]
public sealed class DevicesController : ControllerBase
{
    private readonly CreateDeviceUseCase _create;
    private readonly UpdateDeviceUseCase _update;
    private readonly PatchDeviceUseCase _patch;
    private readonly GetDeviceByIdUseCase _getById;
    private readonly GetAllDevicesUseCase _getAll;
    private readonly GetDevicesByBrandUseCase _getByBrand;
    private readonly GetDevicesByStateUseCase _getByState;
    private readonly DeleteDeviceUseCase _delete;

    public DevicesController(
        CreateDeviceUseCase create,
        UpdateDeviceUseCase update,
        PatchDeviceUseCase patch,
        GetDeviceByIdUseCase getById,
        GetAllDevicesUseCase getAll,
        GetDevicesByBrandUseCase getByBrand,
        GetDevicesByStateUseCase getByState,
        DeleteDeviceUseCase delete)
    {
        _create = create;
        _update = update;
        _patch = patch;
        _getById = getById;
        _getAll = getAll;
        _getByBrand = getByBrand;
        _getByState = getByState;
        _delete = delete;
    }

    // ---------------- CREATE ----------------
    [HttpPost]
    public async Task<IActionResult> Create(CreateDeviceCommandDto request)
    {
        var command = new CreateDeviceCommand(request.Name, request.Brand);
        var result = await _create.ExecuteAsync(command);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result
        );
    }

    // ---------------- UPDATE (PUT completo) ----------------
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateDeviceCommandDto request)
    {
        var command = new UpdateDeviceCommand(
            id,
            request.Name,
            request.Brand,
            request.State
        );

        var result = await _update.ExecuteAsync(command);
        return Ok(result);
    }

    // ---------------- PATCH (atualização parcial) ----------------
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> Patch(Guid id, [FromBody] PatchDeviceCommandDto request)
    {
        if (request == null)
            return BadRequest("Request body cannot be null.");

        // Criando o command usando o Id da URL, não do payload
        var command = new PatchDeviceCommand
        {
            Id = id,                  // Id vem da URL
            Name = request.Name,       // Campos opcionais do payload
            Brand = request.Brand,
            State = request.State
        };

        var result = await _patch.ExecuteAsync(command);
        return Ok(result);
    }

    // ---------------- GET BY ID ----------------
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _getById.ExecuteAsync(id);

        if (result == null)
        {
            // Retornar 404 NotFound quando o dispositivo não existir
            return NotFound(new { message = "Device not found." });
        }

        return Ok(result);
    }

    // ---------------- GET ALL ----------------
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _getAll.ExecuteAsync();
        return Ok(result);
    }

    // ---------------- GET BY BRAND ----------------
    [HttpGet("brand/{brand}")]
    public async Task<IActionResult> GetByBrand(string brand)
    {
        var result = await _getByBrand.ExecuteAsync(brand);
        return Ok(result);
    }

    // ---------------- GET BY STATE ----------------
    [HttpGet("state/{state}")]
    public async Task<IActionResult> GetByState(DeviceState state)
    {
        var result = await _getByState.ExecuteAsync(state);
        return Ok(result);
    }

    // ---------------- DELETE ----------------
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _delete.ExecuteAsync(id);
            return NoContent(); // 204 quando deletado com sucesso
        }
        catch (Devices.Domain.Exceptions.ConflictException ex)
        {
            return Conflict(new { message = ex.Message }); // 409 para dispositivos in-use
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message }); // 404 quando device não existe
        }
    }
}