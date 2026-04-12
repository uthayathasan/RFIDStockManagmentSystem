using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RSMS.Application.Common.Models;
using RSMS.Application.Features.Warehouses.Commands.CreateLocation;
using RSMS.Application.Features.Warehouses.Commands.CreateWarehouse;
using RSMS.Application.Features.Warehouses.Commands.CreateZone;
using RSMS.Application.Features.Warehouses.Commands.DeleteLocation;
using RSMS.Application.Features.Warehouses.Commands.DeleteWarehouse;
using RSMS.Application.Features.Warehouses.Commands.DeleteZone;
using RSMS.Application.Features.Warehouses.Commands.UpdateLocation;
using RSMS.Application.Features.Warehouses.Commands.UpdateWarehouse;
using RSMS.Application.Features.Warehouses.Commands.UpdateZone;
using RSMS.Application.Features.Warehouses.Queries.GetLocationsByZone;
using RSMS.Application.Features.Warehouses.Queries.GetWarehouseById;
using RSMS.Application.Features.Warehouses.Queries.GetWarehouses;
using RSMS.Application.Features.Warehouses.Queries.GetZonesByWarehouse;

namespace RSMS.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/warehouses")]
[Authorize]
public sealed class WarehousesController(IMediator mediator) : ControllerBase
{
    // ── Warehouses ───────────────────────────────────────────

    [HttpGet]
    [ProducesResponseType(typeof(PaginatedList<WarehouseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] GetWarehousesQuery query,
        CancellationToken ct)
        => Ok(await mediator.Send(query, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(WarehouseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
        => Ok(await mediator.Send(new GetWarehouseByIdQuery(id), ct));

    [HttpPost]
    [Authorize(Roles = "Admin,WarehouseManager")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        [FromBody] CreateWarehouseCommand command,
        CancellationToken ct)
    {
        var id = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,WarehouseManager")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateWarehouseCommand command,
        CancellationToken ct)
    {
        command.Id = id;
        await mediator.Send(command, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await mediator.Send(new DeleteWarehouseCommand(id), ct);
        return NoContent();
    }

    // ── Zones ────────────────────────────────────────────────

    [HttpGet("{warehouseId:int}/zones")]
    [ProducesResponseType(typeof(IReadOnlyList<ZoneDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetZones(int warehouseId, CancellationToken ct)
        => Ok(await mediator.Send(new GetZonesByWarehouseQuery(warehouseId), ct));

    [HttpPost("{warehouseId:int}/zones")]
    [Authorize(Roles = "Admin,WarehouseManager")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateZone(
        int warehouseId,
        [FromBody] CreateZoneCommand command,
        CancellationToken ct)
    {
        var cmd = command with { WarehouseId = warehouseId };
        var id = await mediator.Send(cmd, ct);
        return Created($"api/v1/warehouses/{warehouseId}/zones/{id}", new { id });
    }

    [HttpPut("{warehouseId:int}/zones/{zoneId:int}")]
    [Authorize(Roles = "Admin,WarehouseManager")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateZone(
        int warehouseId,
        int zoneId,
        [FromBody] UpdateZoneCommand command,
        CancellationToken ct)
    {
        command.Id = zoneId;
        command.WarehouseId = warehouseId;
        await mediator.Send(command, ct);
        return NoContent();
    }

    [HttpDelete("{warehouseId:int}/zones/{zoneId:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteZone(
        int warehouseId,
        int zoneId,
        CancellationToken ct)
    {
        await mediator.Send(new DeleteZoneCommand(warehouseId, zoneId), ct);
        return NoContent();
    }

    // ── Locations ────────────────────────────────────────────

    [HttpGet("{warehouseId:int}/zones/{zoneId:int}/locations")]
    [ProducesResponseType(typeof(IReadOnlyList<LocationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLocations(
        int warehouseId,
        int zoneId,
        CancellationToken ct)
        => Ok(await mediator.Send(new GetLocationsByZoneQuery(warehouseId, zoneId), ct));

    [HttpPost("{warehouseId:int}/zones/{zoneId:int}/locations")]
    [Authorize(Roles = "Admin,WarehouseManager")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateLocation(
        int warehouseId,
        int zoneId,
        [FromBody] CreateLocationCommand command,
        CancellationToken ct)
    {
        var cmd = command with { WarehouseId = warehouseId, ZoneId = zoneId };
        var id = await mediator.Send(cmd, ct);
        return Created($"api/v1/warehouses/{warehouseId}/zones/{zoneId}/locations/{id}", new { id });
    }

    [HttpPut("{warehouseId:int}/zones/{zoneId:int}/locations/{locationId:int}")]
    [Authorize(Roles = "Admin,WarehouseManager")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateLocation(
        int warehouseId,
        int zoneId,
        int locationId,
        [FromBody] UpdateLocationCommand command,
        CancellationToken ct)
    {
        command.Id = locationId;
        command.ZoneId = zoneId;
        command.WarehouseId = warehouseId;
        await mediator.Send(command, ct);
        return NoContent();
    }

    [HttpDelete("{warehouseId:int}/zones/{zoneId:int}/locations/{locationId:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteLocation(
        int warehouseId,
        int zoneId,
        int locationId,
        CancellationToken ct)
    {
        await mediator.Send(new DeleteLocationCommand(warehouseId, zoneId, locationId), ct);
        return NoContent();
    }
}
