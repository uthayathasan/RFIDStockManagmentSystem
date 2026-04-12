using AutoMapper;
using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Warehouses.Queries.GetZonesByWarehouse;

public sealed class GetZonesByWarehouseQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetZonesByWarehouseQuery, IReadOnlyList<ZoneDto>>
{
    public async Task<IReadOnlyList<ZoneDto>> Handle(
        GetZonesByWarehouseQuery request,
        CancellationToken cancellationToken)
    {
        var warehouseExists = await unitOfWork.Warehouses
            .ExistsAsync(w => w.Id == request.WarehouseId, cancellationToken);
        if (!warehouseExists)
            throw new NotFoundException(nameof(Warehouse), request.WarehouseId);

        var zones = await unitOfWork.Zones.GetByWarehouseAsync(request.WarehouseId, cancellationToken);

        return mapper.Map<List<ZoneDto>>(zones);
    }
}
