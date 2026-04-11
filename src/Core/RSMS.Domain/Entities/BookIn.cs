using RSMS.Domain.Common;
using RSMS.Domain.Enums;

namespace RSMS.Domain.Entities;

public sealed class BookIn : SoftDeletableEntity
{
    private static readonly Dictionary<BookInStatus, HashSet<BookInStatus>> AllowedTransitions = new()
    {
        [BookInStatus.Draft] = [BookInStatus.Pending, BookInStatus.InProgress, BookInStatus.Cancelled],
        [BookInStatus.Pending] = [BookInStatus.InProgress, BookInStatus.Cancelled],
        [BookInStatus.InProgress] = [BookInStatus.Completed, BookInStatus.Cancelled],
        [BookInStatus.Completed] = [],
        [BookInStatus.Cancelled] = [],
    };

    public string BookInNumber { get; private set; } = string.Empty;
    public int? PurchaseOrderId { get; private set; }
    public int? SupplierId { get; private set; }
    public int WarehouseId { get; private set; }
    public int? ReceivingZoneId { get; private set; }
    public BookInStatus Status { get; private set; }
    public string? ReceivedBy { get; private set; }
    public DateTime? ReceivedAt { get; private set; }
    public string? Notes { get; private set; }
    public int TotalItems { get; private set; }
    public int TotalQuantity { get; private set; }

    // Navigation
    public PurchaseOrder? PurchaseOrder { get; private set; }
    public Supplier? Supplier { get; private set; }
    public Warehouse Warehouse { get; private set; } = null!;
    public Zone? ReceivingZone { get; private set; }
    public ICollection<BookInLine> Lines { get; private set; } = [];
    public ICollection<BookInRfidScan> RfidScans { get; private set; } = [];

    private BookIn() { }

    public BookIn(string bookInNumber, int warehouseId, int? supplierId, int? purchaseOrderId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bookInNumber);

        BookInNumber = bookInNumber;
        WarehouseId = warehouseId;
        SupplierId = supplierId;
        PurchaseOrderId = purchaseOrderId;
        Status = BookInStatus.Draft;
    }

    public void Update(int? supplierId, int? purchaseOrderId, int? receivingZoneId, string? notes)
    {
        EnsureEditable();
        SupplierId = supplierId;
        PurchaseOrderId = purchaseOrderId;
        ReceivingZoneId = receivingZoneId;
        Notes = notes;
    }

    public BookInLine AddLine(int productId, int expectedQuantity, int? locationId, string? batchNumber, DateTime? expiryDate, string? notes)
    {
        EnsureEditable();
        if (expectedQuantity <= 0) throw new ArgumentOutOfRangeException(nameof(expectedQuantity));

        var line = new BookInLine(Id, productId, expectedQuantity, locationId, batchNumber, expiryDate, notes);
        Lines.Add(line);
        RecalculateTotals();
        return line;
    }

    public void StartReceiving(string receivedBy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(receivedBy);
        TransitionTo(BookInStatus.InProgress);
        ReceivedBy = receivedBy;
    }

    public void Complete()
    {
        TransitionTo(BookInStatus.Completed);
        ReceivedAt = DateTime.UtcNow;
        RecalculateTotals();
    }

    public void Cancel()
    {
        TransitionTo(BookInStatus.Cancelled);
    }

    public void RecalculateTotals()
    {
        TotalItems = Lines.Count;
        TotalQuantity = Lines.Sum(l => l.ReceivedQuantity);
    }

    private void TransitionTo(BookInStatus newStatus)
    {
        if (!AllowedTransitions.TryGetValue(Status, out var allowed) || !allowed.Contains(newStatus))
            throw new InvalidOperationException(
                $"Cannot transition BookIn from {Status} to {newStatus}.");
        Status = newStatus;
    }

    private void EnsureEditable()
    {
        if (Status is not (BookInStatus.Draft or BookInStatus.Pending))
            throw new InvalidOperationException($"BookIn cannot be edited in {Status} status.");
    }
}
