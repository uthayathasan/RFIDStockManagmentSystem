using AutoMapper;
using MediatR;
using RSMS.Application.Common.Models;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Suppliers.Queries.GetSuppliers;

public sealed class GetSuppliersQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetSuppliersQuery, PaginatedList<SupplierDto>>
{
    public async Task<PaginatedList<SupplierDto>> Handle(
        GetSuppliersQuery request,
        CancellationToken cancellationToken)
    {
        var suppliers = await unitOfWork.Suppliers.FindAsync(s =>
            (string.IsNullOrWhiteSpace(request.SearchTerm) ||
             s.Name.Contains(request.SearchTerm) ||
             s.Code.Contains(request.SearchTerm) ||
             (s.ContactPerson != null && s.ContactPerson.Contains(request.SearchTerm)) ||
             (s.Email != null && s.Email.Contains(request.SearchTerm)) ||
             (s.City != null && s.City.Contains(request.SearchTerm))) &&
            (!request.IsActive.HasValue || s.IsActive == request.IsActive.Value),
            cancellationToken);

        var sorted = ApplySort(suppliers, request.SortColumn, request.SortDirection);

        var totalCount = sorted.Count;
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var pageIndex = Math.Max(request.PageIndex, 1);
        var items = sorted
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = mapper.Map<List<SupplierDto>>(items);

        return new PaginatedList<SupplierDto>(dtos, totalCount, pageIndex, pageSize);
    }

    private static IReadOnlyList<Supplier> ApplySort(
        IReadOnlyList<Supplier> suppliers,
        string? sortColumn,
        string? sortDirection)
    {
        var desc = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        IEnumerable<Supplier> sorted = sortColumn?.ToLowerInvariant() switch
        {
            "code" => desc ? suppliers.OrderByDescending(s => s.Code) : suppliers.OrderBy(s => s.Code),
            "name" => desc ? suppliers.OrderByDescending(s => s.Name) : suppliers.OrderBy(s => s.Name),
            "contactperson" => desc ? suppliers.OrderByDescending(s => s.ContactPerson) : suppliers.OrderBy(s => s.ContactPerson),
            "city" => desc ? suppliers.OrderByDescending(s => s.City) : suppliers.OrderBy(s => s.City),
            "country" => desc ? suppliers.OrderByDescending(s => s.Country) : suppliers.OrderBy(s => s.Country),
            "rating" => desc ? suppliers.OrderByDescending(s => s.Rating) : suppliers.OrderBy(s => s.Rating),
            "isactive" => desc ? suppliers.OrderByDescending(s => s.IsActive) : suppliers.OrderBy(s => s.IsActive),
            "createdat" => desc ? suppliers.OrderByDescending(s => s.CreatedAt) : suppliers.OrderBy(s => s.CreatedAt),
            _ => suppliers.OrderByDescending(s => s.CreatedAt),
        };
        return sorted.ToList();
    }
}
