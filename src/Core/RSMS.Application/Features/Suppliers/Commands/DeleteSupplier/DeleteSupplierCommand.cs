using MediatR;

namespace RSMS.Application.Features.Suppliers.Commands.DeleteSupplier;

public sealed record DeleteSupplierCommand(int Id) : IRequest;
