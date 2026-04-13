namespace RSMS.Application.Features.RfidTags.Queries.LocateTag;

public sealed record TagLocationDto
{
    public string EPC { get; init; } = string.Empty;
    public int? ReaderId { get; init; }
    public string? ReaderSerialNumber { get; init; }
    public string? WarehouseName { get; init; }
    public string? ZoneName { get; init; }
    public DateTime? LastSeenAt { get; init; }
    public decimal? RSSI { get; init; }
}
