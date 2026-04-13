using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RSMS.Application.Common.Models;
using RSMS.Application.Features.RfidTags.Commands.AssignTag;
using RSMS.Application.Features.RfidTags.Commands.BulkRegisterTags;
using RSMS.Application.Features.RfidTags.Commands.DeactivateTag;
using RSMS.Application.Features.RfidTags.Commands.RegisterTag;
using RSMS.Application.Features.RfidTags.Queries.GetRfidTagByEpc;
using RSMS.Application.Features.RfidTags.Queries.GetRfidTags;
using RSMS.Application.Features.RfidTags.Queries.LocateTag;

namespace RSMS.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/rfid/tags")]
[Authorize]
public sealed class RfidTagsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedList<RfidTagDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] GetRfidTagsQuery query,
        CancellationToken ct)
        => Ok(await mediator.Send(query, ct));

    [HttpGet("{epc}")]
    [ProducesResponseType(typeof(RfidTagDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByEpc(string epc, CancellationToken ct)
        => Ok(await mediator.Send(new GetRfidTagByEpcQuery(epc), ct));

    [HttpGet("{epc}/locate")]
    [ProducesResponseType(typeof(TagLocationDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Locate(string epc, CancellationToken ct)
        => Ok(await mediator.Send(new LocateTagQuery(epc), ct));

    [HttpPost]
    [Authorize(Roles = "Admin,WarehouseManager")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterTagCommand command,
        CancellationToken ct)
    {
        var id = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetByEpc), new { epc = command.EPC }, new { id });
    }

    [HttpPost("bulk-register")]
    [Authorize(Roles = "Admin,WarehouseManager")]
    [ProducesResponseType(typeof(BulkRegisterResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> BulkRegister(
        [FromBody] BulkRegisterTagsCommand command,
        CancellationToken ct)
        => Ok(await mediator.Send(command, ct));

    [HttpPost("assign")]
    [Authorize(Roles = "Admin,WarehouseManager,Supervisor")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Assign(
        [FromBody] AssignTagCommand command,
        CancellationToken ct)
    {
        await mediator.Send(command, ct);
        return NoContent();
    }

    [HttpPost("deactivate")]
    [Authorize(Roles = "Admin,WarehouseManager")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Deactivate(
        [FromBody] DeactivateTagCommand command,
        CancellationToken ct)
    {
        await mediator.Send(command, ct);
        return NoContent();
    }
}
