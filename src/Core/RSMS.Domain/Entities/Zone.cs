using RSMS.Domain.Common;
using RSMS.Domain.Enums;

namespace RSMS.Domain.Entities;

public sealed class Zone : SoftDeletableEntity
{
    public int WarehouseId { get; private set; }
    public string ZoneCode { get; private set; } = string.Empty;
    public ZoneType ZoneType { get; private set; }
    public string? Description { get; private set; }
    public int Capacity { get; private set; }
    public bool IsActive { get; private set; } = true;

    // Navigation
    public Warehouse Warehouse { get; private set; } = null!;
    public ICollection<Location> Locations { get; private set; } = [];
    public ICollection<Inventory> InventoryRecords { get; private set; } = [];
    public ICollection<RfidReader> RfidReaders { get; private set; } = [];

    private Zone() { }

    public Zone(int warehouseId, string zoneCode, ZoneType zoneType, int capacity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(zoneCode);
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));

        WarehouseId = warehouseId;
        ZoneCode = zoneCode.Trim().ToUpperInvariant();
        ZoneType = zoneType;
        Capacity = capacity;
    }

    public void Update(string zoneCode, ZoneType zoneType, string? description, int capacity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(zoneCode);
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));

        ZoneCode = zoneCode.Trim().ToUpperInvariant();
        ZoneType = zoneType;
        Description = description;
        Capacity = capacity;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
