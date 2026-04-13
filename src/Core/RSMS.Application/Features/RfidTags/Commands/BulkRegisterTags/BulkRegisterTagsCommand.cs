using MediatR;
using RSMS.Domain.Enums;

namespace RSMS.Application.Features.RfidTags.Commands.BulkRegisterTags;

public sealed record BulkRegisterTagsCommand : IRequest<BulkRegisterResult>
{
    public IReadOnlyList<BulkTagItem> Tags { get; init; } = [];
}

public sealed record BulkTagItem
{
    public string EPC { get; init; } = string.Empty;
    public string? TID { get; init; }
    public TagType TagType { get; init; }
}

public sealed record BulkRegisterResult
{
    public int RegisteredCount { get; init; }
    public int SkippedCount { get; init; }
    public IReadOnlyList<string> SkippedEPCs { get; init; } = [];
}
