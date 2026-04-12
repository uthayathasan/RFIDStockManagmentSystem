using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Warehouses.Commands.UpdateLocation;

public sealed class UpdateLocationCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateLocationCommand>
{
    public async Task Handle(
        UpdateLocationCommand request,
        CancellationToken cancellationToken)
    {
        var location = await unitOfWork.Locations.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Location), request.Id);

        var zone = await unitOfWork.Zones.GetByIdAsync(request.ZoneId, cancellationToken)
            ?? throw new NotFoundException(nameof(Zone), request.ZoneId);

        if (zone.WarehouseId != request.WarehouseId)
            throw new NotFoundException(nameof(Zone), request.ZoneId);

        if (location.ZoneId != request.ZoneId)
            throw new NotFoundException(nameof(Location), request.Id);

        var codeNormalized = request.LocationCode.Trim().ToUpperInvariant();

        var existing = await unitOfWork.Locations.GetByCodeAsync(request.ZoneId, codeNormalized, cancellationToken);
        if (existing is not null && existing.Id != request.Id)
            throw new ConflictException($"A location with code '{codeNormalized}' already exists in this zone.");

        location.Update(codeNormalized, request.LocationType, request.MaxCapacity);

        if (request.IsActive)
            location.Activate();
        else
            location.Deactivate();

        unitOfWork.Locations.Update(location);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
