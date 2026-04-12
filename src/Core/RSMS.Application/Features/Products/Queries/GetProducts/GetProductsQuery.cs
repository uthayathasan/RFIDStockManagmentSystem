using MediatR;
using RSMS.Application.Common.Models;

namespace RSMS.Application.Features.Products.Queries.GetProducts;

public sealed record GetProductsQuery : IRequest<PaginatedList<ProductDto>>
{
    public int PageIndex { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string? SortColumn { get; init; }
    public string? SortDirection { get; init; }
    public string? SearchTerm { get; init; }
    public int? CategoryId { get; init; }
    public bool? IsActive { get; init; }
}
