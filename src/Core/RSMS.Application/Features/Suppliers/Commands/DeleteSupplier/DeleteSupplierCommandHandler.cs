using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Suppliers.Commands.DeleteSupplier;

public sealed class DeleteSupplierCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteSupplierCommand>
{
    public async Task Handle(
        DeleteSupplierCommand request,
        CancellationToken cancellationToken)
    {
        var supplier = await unitOfWork.Suppliers.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Supplier), request.Id);

        supplier.SoftDelete();
        unitOfWork.Suppliers.Update(supplier);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
