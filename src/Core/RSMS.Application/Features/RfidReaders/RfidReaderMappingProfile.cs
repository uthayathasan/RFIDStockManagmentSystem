using AutoMapper;
using RSMS.Application.Features.RfidReaders.Queries.GetRfidReaders;
using RSMS.Domain.Entities;

namespace RSMS.Application.Features.RfidReaders;

public sealed class RfidReaderMappingProfile : Profile
{
    public RfidReaderMappingProfile()
    {
        CreateMap<RfidReader, RfidReaderDto>()
            .ForMember(d => d.WarehouseName, opt => opt.MapFrom(s => s.Warehouse != null ? s.Warehouse.Name : null))
            .ForMember(d => d.ZoneCode, opt => opt.MapFrom(s => s.Zone != null ? s.Zone.ZoneCode : null));
    }
}
