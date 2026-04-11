using RSMS.Domain.Common;
using RSMS.Domain.Enums;

namespace RSMS.Domain.Entities;

public sealed class SalesOrder : SoftDeletableEntity
{
    private static readonly Dictionary<SOStatus, HashSet<SOStatus>> AllowedTransitions = new()
    {
        [SOStatus.Draft] = [SOStatus.Confirmed, SOStatus.Cancelled],
        [SOStatus.Confirmed] = [SOStatus.Picking, SOStatus.Cancelled],
        [SOStatus.Picking] = [SOStatus.Packed, SOStatus.Cancelled],
        [SOStatus.Packed] = [SOStatus.Shipped, SOStatus.Cancelled],
        [SOStatus.Shipped] = [SOStatus.Delivered],
        [SOStatus.Delivered] = [],
        [SOStatus.Cancelled] = [],
    };

    public string SONumber { get; private set; } = string.Empty;
    public int CustomerId { get; private set; }
    public int WarehouseId { get; private set; }
    public SOStatus Status { get; private set; }
    public DateTime OrderDate { get; private set; }
    public DateTime? RequiredDate { get; private set; }
    public DateTime? ShippedDate { get; private set; }
    public decimal TotalAmount { get; private set; }

    // Navigation
    public Customer Customer { get; private set; } = null!;
    public Warehouse Warehouse { get; private set; } = null!;
    public ICollection<SalesOrderLine> Lines { get; private set; } = [];

    private SalesOrder() { }

    public SalesOrder(
        string soNumber,
        int customerId,
        int warehouseId,
        DateTime orderDate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(soNumber);

        SONumber = soNumber;
        CustomerId = customerId;
        WarehouseId = warehouseId;
        OrderDate = orderDate;
        Status = SOStatus.Draft;
    }

    public void Update(DateTime? requiredDate)
    {
        EnsureEditable();
        RequiredDate = requiredDate;
    }

    public SalesOrderLine AddLine(int productId, int orderedQuantity, decimal unitPrice)
    {
        EnsureEditable();
        if (orderedQuantity <= 0) throw new ArgumentOutOfRangeException(nameof(orderedQuantity));
        if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));

        var line = new SalesOrderLine(Id, productId, orderedQuantity, unitPrice);
        Lines.Add(line);
        RecalculateTotal();
        return line;
    }

    public void Confirm()
    {
        if (Lines.Count == 0)
            throw new InvalidOperationException("Cannot confirm an SO with no lines.");
        TransitionTo(SOStatus.Confirmed);
    }

    public void StartPicking()
    {
        TransitionTo(SOStatus.Picking);
    }

    public void MarkPacked()
    {
        TransitionTo(SOStatus.Packed);
    }

    public void Ship()
    {
        TransitionTo(SOStatus.Shipped);
        ShippedDate = DateTime.UtcNow;
    }

    public void MarkDelivered()
    {
        TransitionTo(SOStatus.Delivered);
    }

    public void Cancel()
    {
        TransitionTo(SOStatus.Cancelled);
    }

    public void RecalculateTotal()
    {
        TotalAmount = Lines.Sum(l => l.LineTotal);
    }

    private void TransitionTo(SOStatus newStatus)
    {
        if (!AllowedTransitions.TryGetValue(Status, out var allowed) || !allowed.Contains(newStatus))
            throw new InvalidOperationException(
                $"Cannot transition SalesOrder from {Status} to {newStatus}.");
        Status = newStatus;
    }

    private void EnsureEditable()
    {
        if (Status != SOStatus.Draft)
            throw new InvalidOperationException($"SalesOrder cannot be edited in {Status} status.");
    }
}
