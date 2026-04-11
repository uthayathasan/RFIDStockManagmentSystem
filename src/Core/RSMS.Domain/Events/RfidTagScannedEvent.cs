using RSMS.Domain.Common;

namespace RSMS.Domain.Events;

public sealed class RfidTagScannedEvent(string epc, int? readerId, string? context) : DomainEvent
{
    public string EPC { get; } = epc;
    public int? ReaderId { get; } = readerId;
    public string? Context { get; } = context;
}
