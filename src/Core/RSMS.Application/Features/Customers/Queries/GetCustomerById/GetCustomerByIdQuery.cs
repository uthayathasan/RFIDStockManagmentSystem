using MediatR;
using RSMS.Application.Features.Customers.Queries.GetCustomers;

namespace RSMS.Application.Features.Customers.Queries.GetCustomerById;

public sealed record GetCustomerByIdQuery(int Id) : IRequest<CustomerDto>;
