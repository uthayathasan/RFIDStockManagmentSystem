using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Customers.Commands.UpdateCustomer;

public sealed class UpdateCustomerCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateCustomerCommand>
{
    public async Task Handle(
        UpdateCustomerCommand request,
        CancellationToken cancellationToken)
    {
        var customer = await unitOfWork.Customers.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Customer), request.Id);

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

        if (request.IsActive)
            customer.Activate();
        else
            customer.Deactivate();

        unitOfWork.Customers.Update(customer);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
