using RSMS.Domain.Common;
using RSMS.Domain.Enums;

namespace RSMS.Domain.Entities;

public sealed class Location : SoftDeletableEntity
{
    public int ZoneId { get; private set; }
    public string LocationCode { get; private set; } = string.Empty;
    public LocationType LocationType { get; private set; }
    public int MaxCapacity { get; private set; }
    public bool IsActive { get; private set; } = true;

    // Navigation
    public Zone Zone { get; private set; } = null!;
    public ICollection<Inventory> InventoryRecords { get; private set; } = [];

    private Location() { }

    public Location(int zoneId, string locationCode, LocationType locationType, int maxCapacity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(locationCode);
        if (maxCapacity <= 0) throw new ArgumentOutOfRangeException(nameof(maxCapacity));

        ZoneId = zoneId;
        LocationCode = locationCode.Trim().ToUpperInvariant();
        LocationType = locationType;
        MaxCapacity = maxCapacity;
    }

    public void Update(string locationCode, LocationType locationType, int maxCapacity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(locationCode);
        if (maxCapacity <= 0) throw new ArgumentOutOfRangeException(nameof(maxCapacity));

        LocationCode = locationCode.Trim().ToUpperInvariant();
        LocationType = locationType;
        MaxCapacity = maxCapacity;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
