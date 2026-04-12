using MediatR;
using RSMS.Domain.Enums;

namespace RSMS.Application.Features.Warehouses.Commands.CreateZone;

public sealed record CreateZoneCommand : IRequest<int>
{
    public int WarehouseId { get; init; }
    public string ZoneCode { get; init; } = string.Empty;
    public ZoneType ZoneType { get; init; }
    public string? Description { get; init; }
    public int Capacity { get; init; }
}
