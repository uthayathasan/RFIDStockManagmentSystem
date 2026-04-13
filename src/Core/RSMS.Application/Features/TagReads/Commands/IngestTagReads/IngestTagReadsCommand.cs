using MediatR;

namespace RSMS.Application.Features.TagReads.Commands.IngestTagReads;

public sealed record IngestTagReadsCommand : IRequest<IngestResult>
{
    public int ReaderId { get; init; }
    public IReadOnlyList<TagReadItem> Reads { get; init; } = [];
}

public sealed record TagReadItem
{
    public string EPC { get; init; } = string.Empty;
    public int? AntennaPort { get; init; }
    public decimal? RSSI { get; init; }
    public DateTime ScannedAt { get; init; }
}

public sealed record IngestResult
{
    public int AcceptedCount { get; init; }
    public int TotalCount { get; init; }
}
