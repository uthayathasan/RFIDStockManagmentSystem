using RSMS.Domain.Common;

namespace RSMS.Domain.Events;

public sealed class StockTransferCompletedEvent(int transferId) : DomainEvent
{
    public int TransferId { get; } = transferId;
}
