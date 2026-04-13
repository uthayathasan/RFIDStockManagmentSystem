using RSMS.Domain.Common;
using RSMS.Domain.Enums;

namespace RSMS.Domain.Entities;

public sealed class StockMovement : AuditableEntity
{
    public int ProductId { get; private set; }
    public int WarehouseId { get; private set; }
    public int? ZoneId { get; private set; }
    public int? LocationId { get; private set; }
    public int? TagId { get; private set; }
    public MovementType MovementType { get; private set; }
    public int Quantity { get; private set; }
    public string? ReferenceNumber { get; private set; }
    public int? ReferenceId { get; private set; }
    public string? RecordedBy { get; private set; }
    public DateTime MovementDate { get; private set; }
    public string? Notes { get; private set; }

    // Navigation
    public Product Product { get; private set; } = null!;
    public Warehouse Warehouse { get; private set; } = null!;
    public Zone? Zone { get; private set; }
    public Location? Location { get; private set; }
    public RfidTag? Tag { get; private set; }

    private StockMovement() { }

    public StockMovement(
        int productId,
        int warehouseId,
        int? zoneId,
        int? locationId,
        int? tagId,
        MovementType movementType,
        int quantity,
        string? referenceNumber,
        int? referenceId,
        string? recordedBy,
        DateTime movementDate,
        string? notes)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");

        ProductId = productId;
        WarehouseId = warehouseId;
        ZoneId = zoneId;
        LocationId = locationId;
        TagId = tagId;
        MovementType = movementType;
        Quantity = quantity;
        ReferenceNumber = referenceNumber;
        ReferenceId = referenceId;
        RecordedBy = recordedBy;
        MovementDate = movementDate;
        Notes = notes;
    }
}
