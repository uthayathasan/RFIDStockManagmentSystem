using MediatR;
using RSMS.Domain.Enums;

namespace RSMS.Application.Features.RfidReaders.Commands.UpdateReader;

public sealed class UpdateReaderCommand : IRequest
{
    public int Id { get; set; }
    public int? ZoneId { get; init; }
    public ReaderType ReaderType { get; init; }
    public string? Manufacturer { get; init; }
    public string? Model { get; init; }
    public string? IpAddress { get; init; }
    public int? Port { get; init; }
    public int AntennaCount { get; init; }
}
