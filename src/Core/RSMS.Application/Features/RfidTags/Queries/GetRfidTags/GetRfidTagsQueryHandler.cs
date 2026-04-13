using AutoMapper;
using MediatR;
using RSMS.Application.Common.Models;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.RfidTags.Queries.GetRfidTags;

public sealed class GetRfidTagsQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetRfidTagsQuery, PaginatedList<RfidTagDto>>
{
    public async Task<PaginatedList<RfidTagDto>> Handle(
        GetRfidTagsQuery request,
        CancellationToken cancellationToken)
    {
        var tags = await unitOfWork.RfidTags.FindAsync(t =>
            (string.IsNullOrWhiteSpace(request.SearchTerm) ||
             t.EPC.Contains(request.SearchTerm) ||
             (t.SerialNumber != null && t.SerialNumber.Contains(request.SearchTerm)) ||
             (t.BatchNumber != null && t.BatchNumber.Contains(request.SearchTerm))) &&
            (!request.Status.HasValue || t.Status == request.Status.Value) &&
            (!request.TagType.HasValue || t.TagType == request.TagType.Value) &&
            (!request.ProductId.HasValue || t.ProductId == request.ProductId.Value),
            cancellationToken);

        var sorted = ApplySort(tags, request.SortColumn, request.SortDirection);

        var totalCount = sorted.Count;
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var pageIndex = Math.Max(request.PageIndex, 1);
        var items = sorted
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = mapper.Map<List<RfidTagDto>>(items);

        return new PaginatedList<RfidTagDto>(dtos, totalCount, pageIndex, pageSize);
    }

    private static IReadOnlyList<RfidTag> ApplySort(
        IReadOnlyList<RfidTag> tags,
        string? sortColumn,
        string? sortDirection)
    {
        var desc = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        IEnumerable<RfidTag> sorted = sortColumn?.ToLowerInvariant() switch
        {
            "epc" => desc ? tags.OrderByDescending(t => t.EPC) : tags.OrderBy(t => t.EPC),
            "status" => desc ? tags.OrderByDescending(t => t.Status) : tags.OrderBy(t => t.Status),
            "tagtype" => desc ? tags.OrderByDescending(t => t.TagType) : tags.OrderBy(t => t.TagType),
            "assignedat" => desc ? tags.OrderByDescending(t => t.AssignedAt) : tags.OrderBy(t => t.AssignedAt),
            "serialnumber" => desc ? tags.OrderByDescending(t => t.SerialNumber) : tags.OrderBy(t => t.SerialNumber),
            "createdat" => desc ? tags.OrderByDescending(t => t.CreatedAt) : tags.OrderBy(t => t.CreatedAt),
            _ => tags.OrderByDescending(t => t.CreatedAt),
        };
        return sorted.ToList();
    }
}
