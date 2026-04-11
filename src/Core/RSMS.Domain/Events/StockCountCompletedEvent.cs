using RSMS.Domain.Common;

namespace RSMS.Domain.Events;

public sealed class StockCountCompletedEvent(int countId) : DomainEvent
{
    public int CountId { get; } = countId;
}
