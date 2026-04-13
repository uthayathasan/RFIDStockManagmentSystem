using MediatR;
using RSMS.Application.Common.Models;

namespace RSMS.Application.Features.TagReads.Queries.GetTagReads;

public sealed record GetTagReadsQuery : IRequest<PaginatedList<TagReadDto>>
{
    public int PageIndex { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string? SearchTerm { get; init; }
    public int? ReaderId { get; init; }
    public string? SortColumn { get; init; }
    public string? SortDirection { get; init; }
}
