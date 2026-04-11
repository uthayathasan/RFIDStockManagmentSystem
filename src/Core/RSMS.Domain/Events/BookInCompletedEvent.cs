using RSMS.Domain.Common;

namespace RSMS.Domain.Events;

public sealed class BookInCompletedEvent(int bookInId) : DomainEvent
{
    public int BookInId { get; } = bookInId;
}
