using RSMS.Domain.Common;

namespace RSMS.Domain.Entities;

public sealed class Inventory : AuditableEntity
{
    public int ProductId { get; private set; }
    public int WarehouseId { get; private set; }
    public int? ZoneId { get; private set; }
    public int? LocationId { get; private set; }
    public int QuantityOnHand { get; private set; }
    public int QuantityReserved { get; private set; }
    public DateTime? LastCountedAt { get; private set; }

    public int QuantityAvailable => QuantityOnHand - QuantityReserved;

    // Navigation
    public Product Product { get; private set; } = null!;
    public Warehouse Warehouse { get; private set; } = null!;
    public Zone? Zone { get; private set; }
    public Location? Location { get; private set; }

    private Inventory() { }

    public Inventory(int productId, int warehouseId, int? zoneId, int? locationId)
    {
        ProductId = productId;
        WarehouseId = warehouseId;
        ZoneId = zoneId;
        LocationId = locationId;
        QuantityOnHand = 0;
        QuantityReserved = 0;
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
        QuantityOnHand += quantity;
    }

    public void RemoveStock(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
        if (quantity > QuantityAvailable)
            throw new InvalidOperationException(
                $"Insufficient available stock. Requested: {quantity}, Available: {QuantityAvailable}.");
        QuantityOnHand -= quantity;
    }

    public void Reserve(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
        if (quantity > QuantityAvailable)
            throw new InvalidOperationException(
                $"Insufficient available stock to reserve. Requested: {quantity}, Available: {QuantityAvailable}.");
        QuantityReserved += quantity;
    }

    public void ReleaseReservation(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
        if (quantity > QuantityReserved)
            throw new InvalidOperationException(
                $"Cannot release more than reserved. Requested: {quantity}, Reserved: {QuantityReserved}.");
        QuantityReserved -= quantity;
    }

    public void AdjustQuantity(int newQuantity)
    {
        if (newQuantity < 0) throw new ArgumentOutOfRangeException(nameof(newQuantity), "Quantity cannot be negative.");
        QuantityOnHand = newQuantity;
    }

    public void RecordCount()
    {
        LastCountedAt = DateTime.UtcNow;
    }
}
