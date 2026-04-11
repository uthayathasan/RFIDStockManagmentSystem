using RSMS.Domain.Common;

namespace RSMS.Domain.Events;

public sealed class ReaderOfflineEvent(int readerId, string serialNumber) : DomainEvent
{
    public int ReaderId { get; } = readerId;
    public string SerialNumber { get; } = serialNumber;
}
