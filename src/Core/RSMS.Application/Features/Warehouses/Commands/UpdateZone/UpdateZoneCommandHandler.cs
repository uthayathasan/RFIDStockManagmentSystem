using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Warehouses.Commands.UpdateZone;

public sealed class UpdateZoneCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateZoneCommand>
{
    public async Task Handle(
        UpdateZoneCommand request,
        CancellationToken cancellationToken)
    {
        var zone = await unitOfWork.Zones.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Zone), request.Id);

        if (zone.WarehouseId != request.WarehouseId)
            throw new NotFoundException(nameof(Zone), request.Id);

        var codeNormalized = request.ZoneCode.Trim().ToUpperInvariant();

        var existingZones = await unitOfWork.Zones
            .GetByWarehouseAsync(request.WarehouseId, cancellationToken);
        if (existingZones.Any(z => z.Id != request.Id &&
            z.ZoneCode.Equals(codeNormalized, StringComparison.OrdinalIgnoreCase)))
            throw new ConflictException($"A zone with code '{codeNormalized}' already exists in this warehouse.");

        zone.Update(codeNormalized, request.ZoneType, request.Description, request.Capacity);

        if (request.IsActive)
            zone.Activate();
        else
            zone.Deactivate();

        unitOfWork.Zones.Update(zone);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
