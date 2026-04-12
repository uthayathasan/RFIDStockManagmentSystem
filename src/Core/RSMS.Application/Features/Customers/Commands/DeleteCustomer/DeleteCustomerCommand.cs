using MediatR;

namespace RSMS.Application.Features.Customers.Commands.DeleteCustomer;

public sealed record DeleteCustomerCommand(int Id) : IRequest;
