using RSMS.Domain.Common;
using RSMS.Domain.Enums;

namespace RSMS.Domain.Entities;

public sealed class BookInRfidScan : BaseEntity
{
    public int BookInId { get; private set; }
    public int? BookInLineId { get; private set; }
    public int TagId { get; private set; }
    public DateTime ScannedAt { get; private set; }
    public int? ReaderId { get; private set; }
    public ScanStatus Status { get; private set; }

    // Navigation
    public BookIn BookIn { get; private set; } = null!;
    public BookInLine? BookInLine { get; private set; }
    public RfidTag Tag { get; private set; } = null!;
    public RfidReader? Reader { get; private set; }

    private BookInRfidScan() { }

    public BookInRfidScan(int bookInId, int? bookInLineId, int tagId, int? readerId, ScanStatus status)
    {
        BookInId = bookInId;
        BookInLineId = bookInLineId;
        TagId = tagId;
        ReaderId = readerId;
        Status = status;
        ScannedAt = DateTime.UtcNow;
    }
}
