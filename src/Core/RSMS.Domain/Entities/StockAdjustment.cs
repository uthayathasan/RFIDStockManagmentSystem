using RSMS.Domain.Common;
using RSMS.Domain.Enums;

namespace RSMS.Domain.Entities;

public sealed class StockAdjustment : SoftDeletableEntity
{
    private static readonly Dictionary<AdjustmentStatus, HashSet<AdjustmentStatus>> AllowedTransitions = new()
    {
        [AdjustmentStatus.Draft] = [AdjustmentStatus.Pending],
        [AdjustmentStatus.Pending] = [AdjustmentStatus.Approved, AdjustmentStatus.Rejected],
        [AdjustmentStatus.Approved] = [AdjustmentStatus.Completed],
        [AdjustmentStatus.Rejected] = [],
        [AdjustmentStatus.Completed] = [],
    };

    // Cancelled is not in the enum but we handle it via soft delete
    // Adding a pseudo-cancelled check via soft delete

    public string AdjustmentNumber { get; private set; } = string.Empty;
    public int WarehouseId { get; private set; }
    public int? ZoneId { get; private set; }
    public AdjustmentType AdjustmentType { get; private set; }
    public AdjustmentStatus Status { get; private set; }
    public string? RequestedBy { get; private set; }
    public string? ApprovedBy { get; private set; }
    public string? Reason { get; private set; }
    public string? Notes { get; private set; }

    // Navigation
    public Warehouse Warehouse { get; private set; } = null!;
    public Zone? Zone { get; private set; }
    public ICollection<StockAdjustmentLine> Lines { get; private set; } = [];

    private StockAdjustment() { }

    public StockAdjustment(
        string adjustmentNumber,
        int warehouseId,
        int? zoneId,
        AdjustmentType adjustmentType,
        string requestedBy,
        string? reason)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(adjustmentNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(requestedBy);

        AdjustmentNumber = adjustmentNumber;
        WarehouseId = warehouseId;
        ZoneId = zoneId;
        AdjustmentType = adjustmentType;
        RequestedBy = requestedBy;
        Reason = reason;
        Status = AdjustmentStatus.Draft;
    }

    public void Update(AdjustmentType adjustmentType, int? zoneId, string? reason, string? notes)
    {
        EnsureEditable();
        AdjustmentType = adjustmentType;
        ZoneId = zoneId;
        Reason = reason;
        Notes = notes;
    }

    public StockAdjustmentLine AddLine(
        int productId,
        int? locationId,
        int quantityBefore,
        int adjustmentQuantity,
        string? reason,
        string? batchNumber)
    {
        EnsureEditable();

        var line = new StockAdjustmentLine(
            Id, productId, locationId, quantityBefore, adjustmentQuantity, reason, batchNumber);
        Lines.Add(line);
        return line;
    }

    public void Submit()
    {
        if (Lines.Count == 0)
            throw new InvalidOperationException("Cannot submit an adjustment with no lines.");
        TransitionTo(AdjustmentStatus.Pending);
    }

    public void Approve(string approvedBy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(approvedBy);
        TransitionTo(AdjustmentStatus.Approved);
        ApprovedBy = approvedBy;
    }

    public void Reject(string rejectedBy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rejectedBy);
        TransitionTo(AdjustmentStatus.Rejected);
        ApprovedBy = rejectedBy;
    }

    public void Complete()
    {
        TransitionTo(AdjustmentStatus.Completed);
    }

    private void TransitionTo(AdjustmentStatus newStatus)
    {
        if (!AllowedTransitions.TryGetValue(Status, out var allowed) || !allowed.Contains(newStatus))
            throw new InvalidOperationException(
                $"Cannot transition StockAdjustment from {Status} to {newStatus}.");
        Status = newStatus;
    }

    private void EnsureEditable()
    {
        if (Status != AdjustmentStatus.Draft)
            throw new InvalidOperationException($"StockAdjustment cannot be edited in {Status} status.");
    }
}
