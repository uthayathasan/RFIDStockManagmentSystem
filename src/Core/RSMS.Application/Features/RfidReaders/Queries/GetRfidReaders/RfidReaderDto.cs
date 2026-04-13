using RSMS.Domain.Enums;

namespace RSMS.Application.Features.RfidReaders.Queries.GetRfidReaders;

public sealed record RfidReaderDto
{
    public int Id { get; init; }
    public int WarehouseId { get; init; }
    public string? WarehouseName { get; init; }
    public int? ZoneId { get; init; }
    public string? ZoneCode { get; init; }
    public ReaderType ReaderType { get; init; }
    public string SerialNumber { get; init; } = string.Empty;
    public string? Manufacturer { get; init; }
    public string? Model { get; init; }
    public string? IpAddress { get; init; }
    public int? Port { get; init; }
    public int AntennaCount { get; init; }
    public ReaderStatus Status { get; init; }
    public DateTime? LastHeartbeat { get; init; }
    public DateTime CreatedAt { get; init; }
}
