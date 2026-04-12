using MediatR;
using RSMS.Application.Common.Models;

namespace RSMS.Application.Features.Warehouses.Queries.GetWarehouses;

public sealed record GetWarehousesQuery : IRequest<PaginatedList<WarehouseDto>>
{
    public int PageIndex { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string? SortColumn { get; init; }
    public string? SortDirection { get; init; }
    public string? SearchTerm { get; init; }
    public bool? IsActive { get; init; }
}
