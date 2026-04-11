using RSMS.Domain.Common;

namespace RSMS.Domain.Events;

public sealed class BookOutShippedEvent(int bookOutId) : DomainEvent
{
    public int BookOutId { get; } = bookOutId;
}
