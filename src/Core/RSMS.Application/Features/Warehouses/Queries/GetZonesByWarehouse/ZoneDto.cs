using RSMS.Domain.Enums;

namespace RSMS.Application.Features.Warehouses.Queries.GetZonesByWarehouse;

public sealed record ZoneDto
{
    public int Id { get; init; }
    public int WarehouseId { get; init; }
    public string ZoneCode { get; init; } = string.Empty;
    public ZoneType ZoneType { get; init; }
    public string? Description { get; init; }
    public int Capacity { get; init; }
    public bool IsActive { get; init; }
    public int LocationCount { get; init; }
    public DateTime CreatedAt { get; init; }
}
