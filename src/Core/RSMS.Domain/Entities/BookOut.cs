using RSMS.Domain.Common;
using RSMS.Domain.Enums;

namespace RSMS.Domain.Entities;

public sealed class BookOut : SoftDeletableEntity
{
    private static readonly Dictionary<BookOutStatus, HashSet<BookOutStatus>> AllowedTransitions = new()
    {
        [BookOutStatus.Draft] = [BookOutStatus.Pending, BookOutStatus.Picking, BookOutStatus.Cancelled],
        [BookOutStatus.Pending] = [BookOutStatus.Picking, BookOutStatus.Cancelled],
        [BookOutStatus.Picking] = [BookOutStatus.Packing, BookOutStatus.Cancelled],
        [BookOutStatus.Packing] = [BookOutStatus.ReadyToShip, BookOutStatus.Cancelled],
        [BookOutStatus.ReadyToShip] = [BookOutStatus.Shipped, BookOutStatus.Cancelled],
        [BookOutStatus.Shipped] = [BookOutStatus.Delivered],
        [BookOutStatus.Delivered] = [],
        [BookOutStatus.Cancelled] = [],
    };

    public string BookOutNumber { get; private set; } = string.Empty;
    public string? SalesOrderNumber { get; private set; }
    public int? CustomerId { get; private set; }
    public int WarehouseId { get; private set; }
    public int? ShippingZoneId { get; private set; }
    public BookOutStatus Status { get; private set; }
    public string? PickedBy { get; private set; }
    public string? PackedBy { get; private set; }
    public string? ShippedBy { get; private set; }
    public DateTime? ShippedAt { get; private set; }
    public string? Notes { get; private set; }
    public int TotalItems { get; private set; }
    public int TotalQuantity { get; private set; }
    public string? DeliveryMethod { get; private set; }
    public string? TrackingNumber { get; private set; }

    // Navigation
    public Customer? Customer { get; private set; }
    public Warehouse Warehouse { get; private set; } = null!;
    public Zone? ShippingZone { get; private set; }
    public ICollection<BookOutLine> Lines { get; private set; } = [];
    public ICollection<BookOutRfidScan> RfidScans { get; private set; } = [];

    private BookOut() { }

    public BookOut(string bookOutNumber, int warehouseId, int? customerId, string? salesOrderNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bookOutNumber);

        BookOutNumber = bookOutNumber;
        WarehouseId = warehouseId;
        CustomerId = customerId;
        SalesOrderNumber = salesOrderNumber;
        Status = BookOutStatus.Draft;
    }

    public void Update(int? customerId, string? salesOrderNumber, int? shippingZoneId, string? notes, string? deliveryMethod)
    {
        EnsureEditable();
        CustomerId = customerId;
        SalesOrderNumber = salesOrderNumber;
        ShippingZoneId = shippingZoneId;
        Notes = notes;
        DeliveryMethod = deliveryMethod;
    }

    public BookOutLine AddLine(int productId, int requestedQuantity, int? fromLocationId, string? batchNumber, string? notes)
    {
        EnsureEditable();
        if (requestedQuantity <= 0) throw new ArgumentOutOfRangeException(nameof(requestedQuantity));

        var line = new BookOutLine(Id, productId, requestedQuantity, fromLocationId, batchNumber, notes);
        Lines.Add(line);
        RecalculateTotals();
        return line;
    }

    public void StartPicking(string pickedBy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pickedBy);
        TransitionTo(BookOutStatus.Picking);
        PickedBy = pickedBy;
    }

    public void StartPacking(string packedBy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(packedBy);
        TransitionTo(BookOutStatus.Packing);
        PackedBy = packedBy;
    }

    public void MarkReadyToShip()
    {
        TransitionTo(BookOutStatus.ReadyToShip);
    }

    public void Ship(string shippedBy, string? trackingNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(shippedBy);
        TransitionTo(BookOutStatus.Shipped);
        ShippedBy = shippedBy;
        ShippedAt = DateTime.UtcNow;
        TrackingNumber = trackingNumber;
        RecalculateTotals();
    }

    public void MarkDelivered()
    {
        TransitionTo(BookOutStatus.Delivered);
    }

    public void Cancel()
    {
        TransitionTo(BookOutStatus.Cancelled);
    }

    public void RecalculateTotals()
    {
        TotalItems = Lines.Count;
        TotalQuantity = Lines.Sum(l => l.ShippedQuantity > 0 ? l.ShippedQuantity : l.PickedQuantity);
    }

    private void TransitionTo(BookOutStatus newStatus)
    {
        if (!AllowedTransitions.TryGetValue(Status, out var allowed) || !allowed.Contains(newStatus))
            throw new InvalidOperationException(
                $"Cannot transition BookOut from {Status} to {newStatus}.");
        Status = newStatus;
    }

    private void EnsureEditable()
    {
        if (Status is not (BookOutStatus.Draft or BookOutStatus.Pending))
            throw new InvalidOperationException($"BookOut cannot be edited in {Status} status.");
    }
}
