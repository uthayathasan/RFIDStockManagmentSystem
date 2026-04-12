using AutoMapper;
using RSMS.Application.Features.Products.Queries.GetProducts;
using RSMS.Domain.Entities;

namespace RSMS.Application.Features.Products;

public sealed class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.CategoryName, opt => opt.MapFrom(s => s.Category != null ? s.Category.Name : null));
    }
}
