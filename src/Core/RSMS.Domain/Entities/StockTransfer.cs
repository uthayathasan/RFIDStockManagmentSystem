using RSMS.Domain.Common;
using RSMS.Domain.Enums;

namespace RSMS.Domain.Entities;

public sealed class StockTransfer : SoftDeletableEntity
{
    private static readonly Dictionary<TransferStatus, HashSet<TransferStatus>> AllowedTransitions = new()
    {
        [TransferStatus.Draft] = [TransferStatus.Pending, TransferStatus.Cancelled],
        [TransferStatus.Pending] = [TransferStatus.Approved, TransferStatus.Cancelled],
        [TransferStatus.Approved] = [TransferStatus.InTransit, TransferStatus.Cancelled],
        [TransferStatus.InTransit] = [TransferStatus.Completed, TransferStatus.Cancelled],
        [TransferStatus.Completed] = [],
        [TransferStatus.Cancelled] = [],
    };

    public string TransferNumber { get; private set; } = string.Empty;
    public int FromWarehouseId { get; private set; }
    public int? FromZoneId { get; private set; }
    public int ToWarehouseId { get; private set; }
    public int? ToZoneId { get; private set; }
    public TransferStatus Status { get; private set; }
    public string? RequestedBy { get; private set; }
    public string? ApprovedBy { get; private set; }
    public DateTime? RequestedAt { get; private set; }
    public DateTime? ApprovedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public string? Notes { get; private set; }
    public string? Reason { get; private set; }

    // Navigation
    public Warehouse FromWarehouse { get; private set; } = null!;
    public Zone? FromZone { get; private set; }
    public Warehouse ToWarehouse { get; private set; } = null!;
    public Zone? ToZone { get; private set; }
    public ICollection<StockTransferLine> Lines { get; private set; } = [];
    public ICollection<StockTransferRfidScan> RfidScans { get; private set; } = [];

    private StockTransfer() { }

    public StockTransfer(
        string transferNumber,
        int fromWarehouseId,
        int? fromZoneId,
        int toWarehouseId,
        int? toZoneId,
        string requestedBy,
        string? reason)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(transferNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(requestedBy);

        TransferNumber = transferNumber;
        FromWarehouseId = fromWarehouseId;
        FromZoneId = fromZoneId;
        ToWarehouseId = toWarehouseId;
        ToZoneId = toZoneId;
        RequestedBy = requestedBy;
        Reason = reason;
        Status = TransferStatus.Draft;
        RequestedAt = DateTime.UtcNow;
    }

    public void Update(int? fromZoneId, int? toZoneId, string? notes, string? reason)
    {
        EnsureEditable();
        FromZoneId = fromZoneId;
        ToZoneId = toZoneId;
        Notes = notes;
        Reason = reason;
    }

    public StockTransferLine AddLine(int productId, int requestedQuantity, int? fromLocationId, int? toLocationId, string? batchNumber)
    {
        EnsureEditable();
        if (requestedQuantity <= 0) throw new ArgumentOutOfRangeException(nameof(requestedQuantity));

        var line = new StockTransferLine(Id, productId, requestedQuantity, fromLocationId, toLocationId, batchNumber);
        Lines.Add(line);
        return line;
    }

    public void Submit()
    {
        if (Lines.Count == 0)
            throw new InvalidOperationException("Cannot submit a transfer with no lines.");
        TransitionTo(TransferStatus.Pending);
    }

    public void Approve(string approvedBy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(approvedBy);
        TransitionTo(TransferStatus.Approved);
        ApprovedBy = approvedBy;
        ApprovedAt = DateTime.UtcNow;
    }

    public void StartTransit()
    {
        TransitionTo(TransferStatus.InTransit);
    }

    public void Complete()
    {
        TransitionTo(TransferStatus.Completed);
        CompletedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        TransitionTo(TransferStatus.Cancelled);
    }

    private void TransitionTo(TransferStatus newStatus)
    {
        if (!AllowedTransitions.TryGetValue(Status, out var allowed) || !allowed.Contains(newStatus))
            throw new InvalidOperationException(
                $"Cannot transition StockTransfer from {Status} to {newStatus}.");
        Status = newStatus;
    }

    private void EnsureEditable()
    {
        if (Status is not (TransferStatus.Draft or TransferStatus.Pending))
            throw new InvalidOperationException($"StockTransfer cannot be edited in {Status} status.");
    }
}
