using MediatR;
using RSMS.Domain.Enums;

namespace RSMS.Application.Features.Warehouses.Commands.UpdateZone;

public sealed class UpdateZoneCommand : IRequest
{
    public int Id { get; set; }
    public int WarehouseId { get; set; }
    public string ZoneCode { get; init; } = string.Empty;
    public ZoneType ZoneType { get; init; }
    public string? Description { get; init; }
    public int Capacity { get; init; }
    public bool IsActive { get; init; } = true;
}
