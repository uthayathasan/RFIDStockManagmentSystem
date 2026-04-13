using MediatR;
using RSMS.Domain.Enums;

namespace RSMS.Application.Features.RfidReaders.Commands.CreateReader;

public sealed record CreateReaderCommand : IRequest<int>
{
    public int WarehouseId { get; init; }
    public int? ZoneId { get; init; }
    public ReaderType ReaderType { get; init; }
    public string SerialNumber { get; init; } = string.Empty;
    public string? Manufacturer { get; init; }
    public string? Model { get; init; }
    public string? IpAddress { get; init; }
    public int? Port { get; init; }
    public int AntennaCount { get; init; }
}
