using AutoMapper;
using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Warehouses.Queries.GetLocationsByZone;

public sealed class GetLocationsByZoneQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetLocationsByZoneQuery, IReadOnlyList<LocationDto>>
{
    public async Task<IReadOnlyList<LocationDto>> Handle(
        GetLocationsByZoneQuery request,
        CancellationToken cancellationToken)
    {
        var zone = await unitOfWork.Zones.GetByIdAsync(request.ZoneId, cancellationToken)
            ?? throw new NotFoundException(nameof(Zone), request.ZoneId);

        if (zone.WarehouseId != request.WarehouseId)
            throw new NotFoundException(nameof(Zone), request.ZoneId);

        var locations = await unitOfWork.Locations.GetByZoneAsync(request.ZoneId, cancellationToken);

        return mapper.Map<List<LocationDto>>(locations);
    }
}
