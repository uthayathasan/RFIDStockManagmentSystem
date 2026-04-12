using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Warehouses.Commands.CreateZone;

public sealed class CreateZoneCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<CreateZoneCommand, int>
{
    public async Task<int> Handle(
        CreateZoneCommand request,
        CancellationToken cancellationToken)
    {
        var warehouseExists = await unitOfWork.Warehouses
            .ExistsAsync(w => w.Id == request.WarehouseId, cancellationToken);
        if (!warehouseExists)
            throw new NotFoundException(nameof(Warehouse), request.WarehouseId);

        var codeNormalized = request.ZoneCode.Trim().ToUpperInvariant();

        var existingZones = await unitOfWork.Zones
            .GetByWarehouseAsync(request.WarehouseId, cancellationToken);
        if (existingZones.Any(z => z.ZoneCode.Equals(codeNormalized, StringComparison.OrdinalIgnoreCase)))
            throw new ConflictException($"A zone with code '{codeNormalized}' already exists in this warehouse.");

        var zone = new Zone(request.WarehouseId, codeNormalized, request.ZoneType, request.Capacity);

        if (!string.IsNullOrWhiteSpace(request.Description))
            zone.Update(codeNormalized, request.ZoneType, request.Description, request.Capacity);

        await unitOfWork.Zones.AddAsync(zone, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return zone.Id;
    }
}
