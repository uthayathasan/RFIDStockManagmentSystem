using MediatR;
using RSMS.Domain.Enums;

namespace RSMS.Application.Features.RfidReaders.Queries.GetReaderStatus;

public sealed record GetReaderStatusQuery(int Id) : IRequest<ReaderStatusDto>;

public sealed record ReaderStatusDto
{
    public int Id { get; init; }
    public string SerialNumber { get; init; } = string.Empty;
    public ReaderStatus Status { get; init; }
    public DateTime? LastHeartbeat { get; init; }
    public bool IsStale { get; init; }
}
