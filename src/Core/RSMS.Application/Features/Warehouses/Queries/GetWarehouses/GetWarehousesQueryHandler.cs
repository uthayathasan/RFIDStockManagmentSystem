using AutoMapper;
using MediatR;
using RSMS.Application.Common.Models;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Warehouses.Queries.GetWarehouses;

public sealed class GetWarehousesQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetWarehousesQuery, PaginatedList<WarehouseDto>>
{
    public async Task<PaginatedList<WarehouseDto>> Handle(
        GetWarehousesQuery request,
        CancellationToken cancellationToken)
    {
        var warehouses = await unitOfWork.Warehouses.FindAsync(w =>
            (string.IsNullOrWhiteSpace(request.SearchTerm) ||
             w.Name.Contains(request.SearchTerm) ||
             w.Code.Contains(request.SearchTerm) ||
             (w.City != null && w.City.Contains(request.SearchTerm)) ||
             (w.ManagerName != null && w.ManagerName.Contains(request.SearchTerm))) &&
            (!request.IsActive.HasValue || w.IsActive == request.IsActive.Value),
            cancellationToken);

        var sorted = ApplySort(warehouses, request.SortColumn, request.SortDirection);

        var totalCount = sorted.Count;
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var pageIndex = Math.Max(request.PageIndex, 1);
        var items = sorted
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = mapper.Map<List<WarehouseDto>>(items);

        return new PaginatedList<WarehouseDto>(dtos, totalCount, pageIndex, pageSize);
    }

    private static IReadOnlyList<Warehouse> ApplySort(
        IReadOnlyList<Warehouse> warehouses,
        string? sortColumn,
        string? sortDirection)
    {
        var desc = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        IEnumerable<Warehouse> sorted = sortColumn?.ToLowerInvariant() switch
        {
            "code" => desc ? warehouses.OrderByDescending(w => w.Code) : warehouses.OrderBy(w => w.Code),
            "name" => desc ? warehouses.OrderByDescending(w => w.Name) : warehouses.OrderBy(w => w.Name),
            "city" => desc ? warehouses.OrderByDescending(w => w.City) : warehouses.OrderBy(w => w.City),
            "country" => desc ? warehouses.OrderByDescending(w => w.Country) : warehouses.OrderBy(w => w.Country),
            "capacity" => desc ? warehouses.OrderByDescending(w => w.Capacity) : warehouses.OrderBy(w => w.Capacity),
            "managername" => desc ? warehouses.OrderByDescending(w => w.ManagerName) : warehouses.OrderBy(w => w.ManagerName),
            "isactive" => desc ? warehouses.OrderByDescending(w => w.IsActive) : warehouses.OrderBy(w => w.IsActive),
            "createdat" => desc ? warehouses.OrderByDescending(w => w.CreatedAt) : warehouses.OrderBy(w => w.CreatedAt),
            _ => warehouses.OrderByDescending(w => w.CreatedAt),
        };
        return sorted.ToList();
    }
}
