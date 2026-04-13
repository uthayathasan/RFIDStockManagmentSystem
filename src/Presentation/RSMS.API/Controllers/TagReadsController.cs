using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using RSMS.Application.Common.Models;
using RSMS.Application.Features.TagReads.Commands.IngestTagReads;
using RSMS.Application.Features.TagReads.Queries.GetTagReads;
using RSMS.API.Hubs;

namespace RSMS.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/rfid/reads")]
[Authorize]
public sealed class TagReadsController(
    IMediator mediator,
    IHubContext<RfidHub> rfidHub) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedList<TagReadDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] GetTagReadsQuery query,
        CancellationToken ct)
        => Ok(await mediator.Send(query, ct));

    [HttpPost("ingest")]
    [ProducesResponseType(typeof(IngestResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> Ingest(
        [FromBody] IngestTagReadsCommand command,
        CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);

        // Broadcast each tag read to connected SignalR clients
        foreach (var read in command.Reads)
        {
            await rfidHub.Clients.All.SendAsync(
                RfidHubMethods.SendTagRead,
                new
                {
                    epc = read.EPC,
                    readerId = command.ReaderId,
                    antennaPort = read.AntennaPort,
                    rssi = read.RSSI,
                    scannedAt = read.ScannedAt,
                },
                ct);
        }

        return Ok(result);
    }
}
