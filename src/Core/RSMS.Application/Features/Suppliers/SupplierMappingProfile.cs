using AutoMapper;
using RSMS.Application.Features.Suppliers.Queries.GetSuppliers;
using RSMS.Domain.Entities;

namespace RSMS.Application.Features.Suppliers;

public sealed class SupplierMappingProfile : Profile
{
    public SupplierMappingProfile()
    {
        CreateMap<Supplier, SupplierDto>();
    }
}
