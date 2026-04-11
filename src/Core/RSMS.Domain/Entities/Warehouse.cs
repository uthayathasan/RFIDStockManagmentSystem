using RSMS.Domain.Common;

namespace RSMS.Domain.Entities;

public sealed class Warehouse : SoftDeletableEntity
{
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Address { get; private set; }
    public string? City { get; private set; }
    public string? Country { get; private set; }
    public int Capacity { get; private set; }
    public string? ManagerName { get; private set; }
    public string? ContactPhone { get; private set; }
    public bool IsActive { get; private set; } = true;

    // Navigation
    public ICollection<Zone> Zones { get; private set; } = [];
    public ICollection<Inventory> InventoryRecords { get; private set; } = [];
    public ICollection<RfidReader> RfidReaders { get; private set; } = [];
    public ICollection<BookIn> BookIns { get; private set; } = [];
    public ICollection<BookOut> BookOuts { get; private set; } = [];
    public ICollection<StockAdjustment> StockAdjustments { get; private set; } = [];
    public ICollection<StockCount> StockCounts { get; private set; } = [];
    public ICollection<PurchaseOrder> PurchaseOrders { get; private set; } = [];

    private Warehouse() { }

    public Warehouse(string code, string name, int capacity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));

        Code = code.Trim().ToUpperInvariant();
        Name = name;
        Capacity = capacity;
    }

    public void Update(
        string name,
        string? address,
        string? city,
        string? country,
        int capacity,
        string? managerName,
        string? contactPhone)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));

        Name = name;
        Address = address;
        City = city;
        Country = country;
        Capacity = capacity;
        ManagerName = managerName;
        ContactPhone = contactPhone;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
