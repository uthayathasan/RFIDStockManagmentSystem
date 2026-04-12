using RSMS.Domain.Enums;

namespace RSMS.Application.Features.Warehouses.Queries.GetLocationsByZone;

public sealed record LocationDto
{
    public int Id { get; init; }
    public int ZoneId { get; init; }
    public string LocationCode { get; init; } = string.Empty;
    public LocationType LocationType { get; init; }
    public int MaxCapacity { get; init; }
    public bool IsActive { get; init; }
    public DateTime CreatedAt { get; init; }
}
