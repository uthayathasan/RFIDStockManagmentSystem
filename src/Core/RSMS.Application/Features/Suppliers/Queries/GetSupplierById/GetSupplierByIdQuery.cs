using MediatR;
using RSMS.Application.Features.Suppliers.Queries.GetSuppliers;

namespace RSMS.Application.Features.Suppliers.Queries.GetSupplierById;

public sealed record GetSupplierByIdQuery(int Id) : IRequest<SupplierDto>;
