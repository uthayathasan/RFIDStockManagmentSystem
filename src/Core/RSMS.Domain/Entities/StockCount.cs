using RSMS.Domain.Common;
using RSMS.Domain.Enums;

namespace RSMS.Domain.Entities;

public sealed class StockCount : SoftDeletableEntity
{
    private static readonly Dictionary<CountStatus, HashSet<CountStatus>> AllowedTransitions = new()
    {
        [CountStatus.Planned] = [CountStatus.InProgress],
        [CountStatus.InProgress] = [CountStatus.Counting],
        [CountStatus.Counting] = [CountStatus.Review],
        [CountStatus.Review] = [CountStatus.Approved, CountStatus.Counting],
        [CountStatus.Approved] = [CountStatus.Completed],
        [CountStatus.Completed] = [],
    };

    // Cancelled handled via InvalidOperationException check
    private static readonly HashSet<CountStatus> CancellableStatuses =
        [CountStatus.Planned, CountStatus.InProgress];

    public string CountNumber { get; private set; } = string.Empty;
    public int WarehouseId { get; private set; }
    public int? ZoneId { get; private set; }
    public CountType CountType { get; private set; }
    public CountStatus Status { get; private set; }
    public DateTime? ScheduledDate { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public string? CountedBy { get; private set; }
    public string? ApprovedBy { get; private set; }
    public int TotalExpected { get; private set; }
    public int TotalCounted { get; private set; }
    public int VarianceCount { get; private set; }

    // Navigation
    public Warehouse Warehouse { get; private set; } = null!;
    public Zone? Zone { get; private set; }
    public ICollection<StockCountLine> Lines { get; private set; } = [];
    public ICollection<StockCountRfidScan> RfidScans { get; private set; } = [];

    private StockCount() { }

    public StockCount(
        string countNumber,
        int warehouseId,
        int? zoneId,
        CountType countType,
        DateTime? scheduledDate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(countNumber);

        CountNumber = countNumber;
        WarehouseId = warehouseId;
        ZoneId = zoneId;
        CountType = countType;
        ScheduledDate = scheduledDate;
        Status = CountStatus.Planned;
    }

    public StockCountLine AddLine(int productId, int? locationId, int systemQuantity)
    {
        if (Status is not (CountStatus.Planned or CountStatus.InProgress))
            throw new InvalidOperationException($"Cannot add lines in {Status} status.");

        var line = new StockCountLine(Id, productId, locationId, systemQuantity);
        Lines.Add(line);
        return line;
    }

    public void Start(string countedBy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(countedBy);
        TransitionTo(CountStatus.InProgress);
        CountedBy = countedBy;
        StartedAt = DateTime.UtcNow;
    }

    public void BeginCounting()
    {
        TransitionTo(CountStatus.Counting);
    }

    public void SubmitForReview()
    {
        TransitionTo(CountStatus.Review);
        RecalculateTotals();
    }

    public void Approve(string approvedBy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(approvedBy);
        TransitionTo(CountStatus.Approved);
        ApprovedBy = approvedBy;
    }

    public void SendBackForRecount()
    {
        TransitionTo(CountStatus.Counting);
    }

    public void Complete()
    {
        TransitionTo(CountStatus.Completed);
        CompletedAt = DateTime.UtcNow;
        RecalculateTotals();
    }

    public void Cancel()
    {
        if (!CancellableStatuses.Contains(Status))
            throw new InvalidOperationException(
                $"Cannot cancel StockCount in {Status} status.");
        Status = CountStatus.Planned; // Reset — caller should then soft-delete
        SoftDelete();
    }

    public void RecalculateTotals()
    {
        TotalExpected = Lines.Sum(l => l.SystemQuantity);
        TotalCounted = Lines.Sum(l => l.CountedQuantity);
        VarianceCount = Lines.Count(l => l.Variance != 0);
    }

    private void TransitionTo(CountStatus newStatus)
    {
        if (!AllowedTransitions.TryGetValue(Status, out var allowed) || !allowed.Contains(newStatus))
            throw new InvalidOperationException(
                $"Cannot transition StockCount from {Status} to {newStatus}.");
        Status = newStatus;
    }
}
