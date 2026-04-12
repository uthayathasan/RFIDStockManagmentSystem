using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Warehouses.Commands.UpdateWarehouse;

public sealed class UpdateWarehouseCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateWarehouseCommand>
{
    public async Task Handle(
        UpdateWarehouseCommand request,
        CancellationToken cancellationToken)
    {
        var warehouse = await unitOfWork.Warehouses.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Warehouse), request.Id);

        warehouse.Update(
            request.Name,
            request.Address,
            request.City,
            request.Country,
            request.Capacity,
            request.ManagerName,
            request.ContactPhone);

        if (request.IsActive)
            warehouse.Activate();
        else
            warehouse.Deactivate();

        unitOfWork.Warehouses.Update(warehouse);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
