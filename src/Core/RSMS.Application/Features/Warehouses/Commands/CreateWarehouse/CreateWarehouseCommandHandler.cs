using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Warehouses.Commands.CreateWarehouse;

public sealed class CreateWarehouseCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<CreateWarehouseCommand, int>
{
    public async Task<int> Handle(
        CreateWarehouseCommand request,
        CancellationToken cancellationToken)
    {
        var codeNormalized = request.Code.Trim().ToUpperInvariant();

        if (await unitOfWork.Warehouses.CodeExistsAsync(codeNormalized, null, cancellationToken))
            throw new ConflictException($"A warehouse with code '{codeNormalized}' already exists.");

        var warehouse = new Warehouse(codeNormalized, request.Name, request.Capacity);

        warehouse.Update(
            request.Name,
            request.Address,
            request.City,
            request.Country,
            request.Capacity,
            request.ManagerName,
            request.ContactPhone);

        await unitOfWork.Warehouses.AddAsync(warehouse, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return warehouse.Id;
    }
}
