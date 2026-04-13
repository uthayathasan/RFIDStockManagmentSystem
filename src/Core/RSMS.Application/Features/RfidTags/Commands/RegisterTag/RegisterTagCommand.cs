using MediatR;
using RSMS.Domain.Enums;

namespace RSMS.Application.Features.RfidTags.Commands.RegisterTag;

public sealed record RegisterTagCommand : IRequest<int>
{
    public string EPC { get; init; } = string.Empty;
    public string? TID { get; init; }
    public TagType TagType { get; init; }
    public DateTime? ExpiryDate { get; init; }
}
