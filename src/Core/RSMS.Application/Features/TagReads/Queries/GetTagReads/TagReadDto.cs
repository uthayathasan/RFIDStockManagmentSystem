namespace RSMS.Application.Features.TagReads.Queries.GetTagReads;

public sealed record TagReadDto
{
    public int Id { get; init; }
    public string EPC { get; init; } = string.Empty;
    public int? ReaderId { get; init; }
    public string? ReaderSerialNumber { get; init; }
    public int? TagId { get; init; }
    public int? AntennaPort { get; init; }
    public decimal? RSSI { get; init; }
    public DateTime ScannedAt { get; init; }
}
