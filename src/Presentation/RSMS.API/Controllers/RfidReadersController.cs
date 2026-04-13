using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RSMS.Application.Common.Models;
using RSMS.Application.Features.RfidReaders.Commands.CreateReader;
using RSMS.Application.Features.RfidReaders.Commands.DeleteReader;
using RSMS.Application.Features.RfidReaders.Commands.PingReader;
using RSMS.Application.Features.RfidReaders.Commands.UpdateReader;
using RSMS.Application.Features.RfidReaders.Queries.GetRfidReaderById;
using RSMS.Application.Features.RfidReaders.Queries.GetRfidReaders;
using RSMS.Application.Features.RfidReaders.Queries.GetReaderStatus;

namespace RSMS.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/rfid/readers")]
[Authorize]
public sealed class RfidReadersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedList<RfidReaderDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] GetRfidReadersQuery query,
        CancellationToken ct)
        => Ok(await mediator.Send(query, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RfidReaderDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
        => Ok(await mediator.Send(new GetRfidReaderByIdQuery(id), ct));

    [HttpGet("{id:int}/status")]
    [ProducesResponseType(typeof(ReaderStatusDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStatus(int id, CancellationToken ct)
        => Ok(await mediator.Send(new GetReaderStatusQuery(id), ct));

    [HttpPost]
    [Authorize(Roles = "Admin,WarehouseManager")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        [FromBody] CreateReaderCommand command,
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
        [FromBody] UpdateReaderCommand command,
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
        await mediator.Send(new DeleteReaderCommand(id), ct);
        return NoContent();
    }

    [HttpPost("{id:int}/ping")]
    [ProducesResponseType(typeof(PingReaderResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> Ping(int id, CancellationToken ct)
        => Ok(await mediator.Send(new PingReaderCommand(id), ct));
}
