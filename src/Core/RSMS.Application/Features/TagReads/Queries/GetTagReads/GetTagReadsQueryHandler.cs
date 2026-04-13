using AutoMapper;
using MediatR;
using RSMS.Application.Common.Models;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.TagReads.Queries.GetTagReads;

public sealed class GetTagReadsQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetTagReadsQuery, PaginatedList<TagReadDto>>
{
    public async Task<PaginatedList<TagReadDto>> Handle(
        GetTagReadsQuery request,
        CancellationToken cancellationToken)
    {
        var reads = await unitOfWork.TagReads.FindAsync(r =>
            (string.IsNullOrWhiteSpace(request.SearchTerm) ||
             r.EPC.Contains(request.SearchTerm) ||
             (r.ReaderSerialNumber != null && r.ReaderSerialNumber.Contains(request.SearchTerm))) &&
            (!request.ReaderId.HasValue || r.ReaderId == request.ReaderId.Value),
            cancellationToken);

        var sorted = ApplySort(reads, request.SortColumn, request.SortDirection);

        var totalCount = sorted.Count;
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var pageIndex = Math.Max(request.PageIndex, 1);
        var items = sorted
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = mapper.Map<List<TagReadDto>>(items);

        return new PaginatedList<TagReadDto>(dtos, totalCount, pageIndex, pageSize);
    }

    private static IReadOnlyList<TagRead> ApplySort(
        IReadOnlyList<TagRead> reads,
        string? sortColumn,
        string? sortDirection)
    {
        var desc = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        IEnumerable<TagRead> sorted = sortColumn?.ToLowerInvariant() switch
        {
            "epc" => desc ? reads.OrderByDescending(r => r.EPC) : reads.OrderBy(r => r.EPC),
            "rssi" => desc ? reads.OrderByDescending(r => r.RSSI) : reads.OrderBy(r => r.RSSI),
            _ => reads.OrderByDescending(r => r.ScannedAt),
        };
        return sorted.ToList();
    }
}
