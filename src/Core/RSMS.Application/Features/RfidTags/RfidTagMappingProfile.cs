using AutoMapper;
using RSMS.Application.Features.RfidTags.Queries.GetRfidTags;
using RSMS.Domain.Entities;

namespace RSMS.Application.Features.RfidTags;

public sealed class RfidTagMappingProfile : Profile
{
    public RfidTagMappingProfile()
    {
        CreateMap<RfidTag, RfidTagDto>()
            .ForMember(d => d.ProductName, opt => opt.MapFrom(s => s.Product != null ? s.Product.Name : null))
            .ForMember(d => d.ProductSku, opt => opt.MapFrom(s => s.Product != null ? s.Product.SKU : null));
    }
}
