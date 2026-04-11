using RSMS.Domain.Common;
using RSMS.Domain.Enums;

namespace RSMS.Domain.Entities;

public sealed class PurchaseOrder : SoftDeletableEntity
{
    private static readonly Dictionary<POStatus, HashSet<POStatus>> AllowedTransitions = new()
    {
        [POStatus.Draft] = [POStatus.Submitted, POStatus.Cancelled],
        [POStatus.Submitted] = [POStatus.Approved, POStatus.Cancelled],
        [POStatus.Approved] = [POStatus.PartiallyReceived, POStatus.FullyReceived, POStatus.Cancelled],
        [POStatus.PartiallyReceived] = [POStatus.FullyReceived, POStatus.Cancelled],
        [POStatus.FullyReceived] = [],
        [POStatus.Cancelled] = [],
    };

    public string PONumber { get; private set; } = string.Empty;
    public int SupplierId { get; private set; }
    public int WarehouseId { get; private set; }
    public POStatus Status { get; private set; }
    public DateTime OrderDate { get; private set; }
    public DateTime? ExpectedDeliveryDate { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string Currency { get; private set; } = "USD";
    public string? Notes { get; private set; }
    public string? ApprovedBy { get; private set; }

    // Navigation
    public Supplier Supplier { get; private set; } = null!;
    public Warehouse Warehouse { get; private set; } = null!;
    public ICollection<PurchaseOrderLine> Lines { get; private set; } = [];
    public ICollection<BookIn> BookIns { get; private set; } = [];

    private PurchaseOrder() { }

    public PurchaseOrder(
        string poNumber,
        int supplierId,
        int warehouseId,
        DateTime orderDate,
        string currency)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(poNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);

        PONumber = poNumber;
        SupplierId = supplierId;
        WarehouseId = warehouseId;
        OrderDate = orderDate;
        Currency = currency.ToUpperInvariant();
        Status = POStatus.Draft;
    }

    public void Update(DateTime? expectedDeliveryDate, string? notes, string currency)
    {
        EnsureEditable();
        ExpectedDeliveryDate = expectedDeliveryDate;
        Notes = notes;
        Currency = currency.ToUpperInvariant();
    }

    public PurchaseOrderLine AddLine(int productId, int orderedQuantity, decimal unitPrice)
    {
        EnsureEditable();
        if (orderedQuantity <= 0) throw new ArgumentOutOfRangeException(nameof(orderedQuantity));
        if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));

        var line = new PurchaseOrderLine(Id, productId, orderedQuantity, unitPrice);
        Lines.Add(line);
        RecalculateTotal();
        return line;
    }

    public void Submit()
    {
        if (Lines.Count == 0)
            throw new InvalidOperationException("Cannot submit a PO with no lines.");
        TransitionTo(POStatus.Submitted);
    }

    public void Approve(string approvedBy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(approvedBy);
        TransitionTo(POStatus.Approved);
        ApprovedBy = approvedBy;
    }

    public void MarkPartiallyReceived()
    {
        TransitionTo(POStatus.PartiallyReceived);
    }

    public void MarkFullyReceived()
    {
        TransitionTo(POStatus.FullyReceived);
    }

    public void Cancel()
    {
        TransitionTo(POStatus.Cancelled);
    }

    public void RecalculateTotal()
    {
        TotalAmount = Lines.Sum(l => l.LineTotal);
    }

    public bool IsFullyReceived =>
        Lines.Count > 0 && Lines.All(l => l.ReceivedQuantity >= l.OrderedQuantity);

    private void TransitionTo(POStatus newStatus)
    {
        if (!AllowedTransitions.TryGetValue(Status, out var allowed) || !allowed.Contains(newStatus))
            throw new InvalidOperationException(
                $"Cannot transition PurchaseOrder from {Status} to {newStatus}.");
        Status = newStatus;
    }

    private void EnsureEditable()
    {
        if (Status is not (POStatus.Draft or POStatus.Submitted))
            throw new InvalidOperationException($"PurchaseOrder cannot be edited in {Status} status.");
    }
}
