using AutoMapper;
using MediatR;
using RSMS.Application.Common.Models;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.RfidReaders.Queries.GetRfidReaders;

public sealed class GetRfidReadersQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetRfidReadersQuery, PaginatedList<RfidReaderDto>>
{
    public async Task<PaginatedList<RfidReaderDto>> Handle(
        GetRfidReadersQuery request,
        CancellationToken cancellationToken)
    {
        var readers = await unitOfWork.RfidReaders.FindAsync(r =>
            (string.IsNullOrWhiteSpace(request.SearchTerm) ||
             r.SerialNumber.Contains(request.SearchTerm) ||
             (r.Manufacturer != null && r.Manufacturer.Contains(request.SearchTerm)) ||
             (r.Model != null && r.Model.Contains(request.SearchTerm)) ||
             (r.IpAddress != null && r.IpAddress.Contains(request.SearchTerm))) &&
            (!request.WarehouseId.HasValue || r.WarehouseId == request.WarehouseId.Value) &&
            (!request.Status.HasValue || r.Status == request.Status.Value),
            cancellationToken);

        var sorted = ApplySort(readers, request.SortColumn, request.SortDirection);

        var totalCount = sorted.Count;
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var pageIndex = Math.Max(request.PageIndex, 1);
        var items = sorted
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = mapper.Map<List<RfidReaderDto>>(items);

        return new PaginatedList<RfidReaderDto>(dtos, totalCount, pageIndex, pageSize);
    }

    private static IReadOnlyList<RfidReader> ApplySort(
        IReadOnlyList<RfidReader> readers,
        string? sortColumn,
        string? sortDirection)
    {
        var desc = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        IEnumerable<RfidReader> sorted = sortColumn?.ToLowerInvariant() switch
        {
            "serialnumber" => desc ? readers.OrderByDescending(r => r.SerialNumber) : readers.OrderBy(r => r.SerialNumber),
            "readertype" => desc ? readers.OrderByDescending(r => r.ReaderType) : readers.OrderBy(r => r.ReaderType),
            "status" => desc ? readers.OrderByDescending(r => r.Status) : readers.OrderBy(r => r.Status),
            "manufacturer" => desc ? readers.OrderByDescending(r => r.Manufacturer) : readers.OrderBy(r => r.Manufacturer),
            "lastheartbeat" => desc ? readers.OrderByDescending(r => r.LastHeartbeat) : readers.OrderBy(r => r.LastHeartbeat),
            "createdat" => desc ? readers.OrderByDescending(r => r.CreatedAt) : readers.OrderBy(r => r.CreatedAt),
            _ => readers.OrderByDescending(r => r.CreatedAt),
        };
        return sorted.ToList();
    }
}
