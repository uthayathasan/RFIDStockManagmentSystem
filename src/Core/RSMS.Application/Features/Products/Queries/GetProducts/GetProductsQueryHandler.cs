using AutoMapper;
using MediatR;
using RSMS.Application.Common.Models;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Products.Queries.GetProducts;

public sealed class GetProductsQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetProductsQuery, PaginatedList<ProductDto>>
{
    public async Task<PaginatedList<ProductDto>> Handle(
        GetProductsQuery request,
        CancellationToken cancellationToken)
    {
        // Build predicate
        var products = await unitOfWork.Products.FindAsync(p =>
            (string.IsNullOrWhiteSpace(request.SearchTerm) ||
             p.Name.Contains(request.SearchTerm) ||
             p.SKU.Contains(request.SearchTerm) ||
             (p.Brand != null && p.Brand.Contains(request.SearchTerm)) ||
             (p.Barcode != null && p.Barcode.Contains(request.SearchTerm))) &&
            (!request.CategoryId.HasValue || p.CategoryId == request.CategoryId.Value) &&
            (!request.IsActive.HasValue || p.IsActive == request.IsActive.Value),
            cancellationToken);

        // Sort
        var sorted = ApplySort(products, request.SortColumn, request.SortDirection);

        // Paginate
        var totalCount = sorted.Count;
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var pageIndex = Math.Max(request.PageIndex, 1);
        var items = sorted
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = mapper.Map<List<ProductDto>>(items);

        return new PaginatedList<ProductDto>(dtos, totalCount, pageIndex, pageSize);
    }

    private static IReadOnlyList<Product> ApplySort(
        IReadOnlyList<Product> products,
        string? sortColumn,
        string? sortDirection)
    {
        var desc = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        IEnumerable<Product> sorted = sortColumn?.ToLowerInvariant() switch
        {
            "sku" => desc ? products.OrderByDescending(p => p.SKU) : products.OrderBy(p => p.SKU),
            "name" => desc ? products.OrderByDescending(p => p.Name) : products.OrderBy(p => p.Name),
            "unitprice" => desc ? products.OrderByDescending(p => p.UnitPrice) : products.OrderBy(p => p.UnitPrice),
            "costprice" => desc ? products.OrderByDescending(p => p.CostPrice) : products.OrderBy(p => p.CostPrice),
            "brand" => desc ? products.OrderByDescending(p => p.Brand) : products.OrderBy(p => p.Brand),
            "isactive" => desc ? products.OrderByDescending(p => p.IsActive) : products.OrderBy(p => p.IsActive),
            "createdat" => desc ? products.OrderByDescending(p => p.CreatedAt) : products.OrderBy(p => p.CreatedAt),
            _ => products.OrderByDescending(p => p.CreatedAt),
        };
        return sorted.ToList();
    }
}
