using MediatR;

namespace RSMS.Application.Features.RfidReaders.Commands.PingReader;

public sealed record PingReaderCommand(int Id) : IRequest<PingReaderResult>;

public sealed record PingReaderResult
{
    public int Id { get; init; }
    public string SerialNumber { get; init; } = string.Empty;
    public bool IsOnline { get; init; }
    public DateTime HeartbeatRecordedAt { get; init; }
}
