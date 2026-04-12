using MediatR;

namespace RSMS.Application.Features.Warehouses.Commands.DeleteLocation;

public sealed record DeleteLocationCommand(int WarehouseId, int ZoneId, int Id) : IRequest;
