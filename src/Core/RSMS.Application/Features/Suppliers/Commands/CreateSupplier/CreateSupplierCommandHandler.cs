using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Suppliers.Commands.CreateSupplier;

public sealed class CreateSupplierCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<CreateSupplierCommand, int>
{
    public async Task<int> Handle(
        CreateSupplierCommand request,
        CancellationToken cancellationToken)
    {
        var codeNormalized = request.Code.Trim().ToUpperInvariant();

        if (await unitOfWork.Suppliers.CodeExistsAsync(codeNormalized, null, cancellationToken))
            throw new ConflictException($"A supplier with code '{codeNormalized}' already exists.");

        var supplier = new Supplier(codeNormalized, request.Name);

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

        await unitOfWork.Suppliers.AddAsync(supplier, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return supplier.Id;
    }
}
