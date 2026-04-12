using AutoMapper;
using MediatR;
using RSMS.Application.Common.Models;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Customers.Queries.GetCustomers;

public sealed class GetCustomersQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetCustomersQuery, PaginatedList<CustomerDto>>
{
    public async Task<PaginatedList<CustomerDto>> Handle(
        GetCustomersQuery request,
        CancellationToken cancellationToken)
    {
        var customers = await unitOfWork.Customers.FindAsync(c =>
            (string.IsNullOrWhiteSpace(request.SearchTerm) ||
             c.Name.Contains(request.SearchTerm) ||
             c.Code.Contains(request.SearchTerm) ||
             (c.ContactPerson != null && c.ContactPerson.Contains(request.SearchTerm)) ||
             (c.Email != null && c.Email.Contains(request.SearchTerm)) ||
             (c.City != null && c.City.Contains(request.SearchTerm))) &&
            (!request.IsActive.HasValue || c.IsActive == request.IsActive.Value),
            cancellationToken);

        var sorted = ApplySort(customers, request.SortColumn, request.SortDirection);

        var totalCount = sorted.Count;
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var pageIndex = Math.Max(request.PageIndex, 1);
        var items = sorted
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = mapper.Map<List<CustomerDto>>(items);

        return new PaginatedList<CustomerDto>(dtos, totalCount, pageIndex, pageSize);
    }

    private static IReadOnlyList<Customer> ApplySort(
        IReadOnlyList<Customer> customers,
        string? sortColumn,
        string? sortDirection)
    {
        var desc = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        IEnumerable<Customer> sorted = sortColumn?.ToLowerInvariant() switch
        {
            "code" => desc ? customers.OrderByDescending(c => c.Code) : customers.OrderBy(c => c.Code),
            "name" => desc ? customers.OrderByDescending(c => c.Name) : customers.OrderBy(c => c.Name),
            "contactperson" => desc ? customers.OrderByDescending(c => c.ContactPerson) : customers.OrderBy(c => c.ContactPerson),
            "city" => desc ? customers.OrderByDescending(c => c.City) : customers.OrderBy(c => c.City),
            "country" => desc ? customers.OrderByDescending(c => c.Country) : customers.OrderBy(c => c.Country),
            "creditlimit" => desc ? customers.OrderByDescending(c => c.CreditLimit) : customers.OrderBy(c => c.CreditLimit),
            "isactive" => desc ? customers.OrderByDescending(c => c.IsActive) : customers.OrderBy(c => c.IsActive),
            "createdat" => desc ? customers.OrderByDescending(c => c.CreatedAt) : customers.OrderBy(c => c.CreatedAt),
            _ => customers.OrderByDescending(c => c.CreatedAt),
        };
        return sorted.ToList();
    }
}
