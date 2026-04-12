using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Warehouses.Commands.DeleteZone;

public sealed class DeleteZoneCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteZoneCommand>
{
    public async Task Handle(
        DeleteZoneCommand request,
        CancellationToken cancellationToken)
    {
        var zone = await unitOfWork.Zones.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Zone), request.Id);

        if (zone.WarehouseId != request.WarehouseId)
            throw new NotFoundException(nameof(Zone), request.Id);

        zone.SoftDelete();
        unitOfWork.Zones.Update(zone);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
