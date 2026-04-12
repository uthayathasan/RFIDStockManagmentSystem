using AutoMapper;
using RSMS.Application.Features.Customers.Queries.GetCustomers;
using RSMS.Domain.Entities;

namespace RSMS.Application.Features.Customers;

public sealed class CustomerMappingProfile : Profile
{
    public CustomerMappingProfile()
    {
        CreateMap<Customer, CustomerDto>();
    }
}
