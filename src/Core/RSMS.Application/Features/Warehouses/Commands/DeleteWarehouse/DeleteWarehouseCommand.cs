using MediatR;

namespace RSMS.Application.Features.Warehouses.Commands.DeleteWarehouse;

public sealed record DeleteWarehouseCommand(int Id) : IRequest;
