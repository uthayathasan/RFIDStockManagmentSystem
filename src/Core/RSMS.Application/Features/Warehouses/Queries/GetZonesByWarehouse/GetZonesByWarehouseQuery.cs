using MediatR;

namespace RSMS.Application.Features.Warehouses.Queries.GetZonesByWarehouse;

public sealed record GetZonesByWarehouseQuery(int WarehouseId) : IRequest<IReadOnlyList<ZoneDto>>;
