using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Warehouses.Commands.CreateLocation;

public sealed class CreateLocationCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<CreateLocationCommand, int>
{
    public async Task<int> Handle(
        CreateLocationCommand request,
        CancellationToken cancellationToken)
    {
        var zone = await unitOfWork.Zones.GetByIdAsync(request.ZoneId, cancellationToken)
            ?? throw new NotFoundException(nameof(Zone), request.ZoneId);

        if (zone.WarehouseId != request.WarehouseId)
            throw new NotFoundException(nameof(Zone), request.ZoneId);

        var codeNormalized = request.LocationCode.Trim().ToUpperInvariant();

        var existing = await unitOfWork.Locations.GetByCodeAsync(request.ZoneId, codeNormalized, cancellationToken);
        if (existing is not null)
            throw new ConflictException($"A location with code '{codeNormalized}' already exists in this zone.");

        var location = new Location(request.ZoneId, codeNormalized, request.LocationType, request.MaxCapacity);

        await unitOfWork.Locations.AddAsync(location, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return location.Id;
    }
}
