using MediatR;

namespace RSMS.Application.Features.RfidTags.Commands.AssignTag;

public sealed record AssignTagCommand : IRequest
{
    public string EPC { get; init; } = string.Empty;
    public int ProductId { get; init; }
    public string? SerialNumber { get; init; }
    public string? BatchNumber { get; init; }
}
