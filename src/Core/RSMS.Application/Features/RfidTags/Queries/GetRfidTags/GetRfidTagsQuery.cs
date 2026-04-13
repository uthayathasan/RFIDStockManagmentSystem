using MediatR;
using RSMS.Application.Common.Models;
using RSMS.Domain.Enums;

namespace RSMS.Application.Features.RfidTags.Queries.GetRfidTags;

public sealed record GetRfidTagsQuery : IRequest<PaginatedList<RfidTagDto>>
{
    public int PageIndex { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string? SortColumn { get; init; }
    public string? SortDirection { get; init; }
    public string? SearchTerm { get; init; }
    public TagStatus? Status { get; init; }
    public TagType? TagType { get; init; }
    public int? ProductId { get; init; }
}
