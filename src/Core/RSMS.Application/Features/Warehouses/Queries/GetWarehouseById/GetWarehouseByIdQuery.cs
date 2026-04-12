using MediatR;
using RSMS.Application.Features.Warehouses.Queries.GetWarehouses;

namespace RSMS.Application.Features.Warehouses.Queries.GetWarehouseById;

public sealed record GetWarehouseByIdQuery(int Id) : IRequest<WarehouseDto>;
