using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Warehouses.Commands.DeleteLocation;

public sealed class DeleteLocationCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteLocationCommand>
{
    public async Task Handle(
        DeleteLocationCommand request,
        CancellationToken cancellationToken)
    {
        var location = await unitOfWork.Locations.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Location), request.Id);

        if (location.ZoneId != request.ZoneId)
            throw new NotFoundException(nameof(Location), request.Id);

        var zone = await unitOfWork.Zones.GetByIdAsync(request.ZoneId, cancellationToken)
            ?? throw new NotFoundException(nameof(Zone), request.ZoneId);

        if (zone.WarehouseId != request.WarehouseId)
            throw new NotFoundException(nameof(Zone), request.ZoneId);

        location.SoftDelete();
        unitOfWork.Locations.Update(location);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
