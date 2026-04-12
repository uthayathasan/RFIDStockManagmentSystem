using MediatR;

namespace RSMS.Application.Features.Warehouses.Commands.DeleteZone;

public sealed record DeleteZoneCommand(int WarehouseId, int Id) : IRequest;
