using RSMS.Domain.Common;

namespace RSMS.Domain.Events;

public sealed class StockAdjustmentCompletedEvent(int adjustmentId) : DomainEvent
{
    public int AdjustmentId { get; } = adjustmentId;
}
