using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Warehouses.Commands.DeleteWarehouse;

public sealed class DeleteWarehouseCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteWarehouseCommand>
{
    public async Task Handle(
        DeleteWarehouseCommand request,
        CancellationToken cancellationToken)
    {
        var warehouse = await unitOfWork.Warehouses.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Warehouse), request.Id);

        warehouse.SoftDelete();
        unitOfWork.Warehouses.Update(warehouse);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
