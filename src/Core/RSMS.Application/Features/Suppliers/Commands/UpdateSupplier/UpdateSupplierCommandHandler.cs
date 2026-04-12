using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Suppliers.Commands.UpdateSupplier;

public sealed class UpdateSupplierCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateSupplierCommand>
{
    public async Task Handle(
        UpdateSupplierCommand request,
        CancellationToken cancellationToken)
    {
        var supplier = await unitOfWork.Suppliers.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Supplier), request.Id);

        supplier.Update(
            request.Name,
            request.ContactPerson,
            request.Email,
            request.Phone,
            request.Address,
            request.City,
            request.Country,
            request.TaxId,
            request.PaymentTerms,
            request.LeadTimeDays,
            request.Rating);

        if (request.IsActive)
            supplier.Activate();
        else
            supplier.Deactivate();

        unitOfWork.Suppliers.Update(supplier);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
