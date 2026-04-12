using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Customers.Commands.CreateCustomer;

public sealed class CreateCustomerCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCustomerCommand, int>
{
    public async Task<int> Handle(
        CreateCustomerCommand request,
        CancellationToken cancellationToken)
    {
        var codeNormalized = request.Code.Trim().ToUpperInvariant();

        if (await unitOfWork.Customers.CodeExistsAsync(codeNormalized, null, cancellationToken))
            throw new ConflictException($"A customer with code '{codeNormalized}' already exists.");

        var customer = new Customer(codeNormalized, request.Name);

        customer.Update(
            request.Name,
            request.ContactPerson,
            request.Email,
            request.Phone,
            request.Address,
            request.City,
            request.Country,
            request.CreditLimit,
            request.PaymentTerms);

        await unitOfWork.Customers.AddAsync(customer, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return customer.Id;
    }
}
