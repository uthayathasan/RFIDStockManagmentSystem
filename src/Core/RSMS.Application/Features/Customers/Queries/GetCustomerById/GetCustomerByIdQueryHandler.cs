using AutoMapper;
using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Application.Features.Customers.Queries.GetCustomers;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Customers.Queries.GetCustomerById;

public sealed class GetCustomerByIdQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetCustomerByIdQuery, CustomerDto>
{
    public async Task<CustomerDto> Handle(
        GetCustomerByIdQuery request,
        CancellationToken cancellationToken)
    {
        var customer = await unitOfWork.Customers.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Customer), request.Id);

        return mapper.Map<CustomerDto>(customer);
    }
}
