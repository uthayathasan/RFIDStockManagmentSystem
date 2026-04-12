using AutoMapper;
using RSMS.Application.Features.Warehouses.Queries.GetLocationsByZone;
using RSMS.Application.Features.Warehouses.Queries.GetWarehouses;
using RSMS.Application.Features.Warehouses.Queries.GetZonesByWarehouse;
using RSMS.Domain.Entities;

namespace RSMS.Application.Features.Warehouses;

public sealed class WarehouseMappingProfile : Profile
{
    public WarehouseMappingProfile()
    {
        CreateMap<Warehouse, WarehouseDto>()
            .ForMember(d => d.ZoneCount, opt => opt.MapFrom(s => s.Zones.Count));

        CreateMap<Zone, ZoneDto>()
            .ForMember(d => d.LocationCount, opt => opt.MapFrom(s => s.Locations.Count));

        CreateMap<Location, LocationDto>();
    }
}
