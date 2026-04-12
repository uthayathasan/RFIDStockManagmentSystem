using MediatR;

namespace RSMS.Application.Features.Warehouses.Queries.GetLocationsByZone;

public sealed record GetLocationsByZoneQuery(int WarehouseId, int ZoneId) : IRequest<IReadOnlyList<LocationDto>>;
