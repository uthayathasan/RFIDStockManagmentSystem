using RSMS.Domain.Common;
using RSMS.Domain.Enums;

namespace RSMS.Domain.Entities;

public sealed class BookOutRfidScan : BaseEntity
{
    public int BookOutId { get; private set; }
    public int? BookOutLineId { get; private set; }
    public int TagId { get; private set; }
    public DateTime ScannedAt { get; private set; }
    public int? ReaderId { get; private set; }
    public ScanStatus Status { get; private set; }

    // Navigation
    public BookOut BookOut { get; private set; } = null!;
    public BookOutLine? BookOutLine { get; private set; }
    public RfidTag Tag { get; private set; } = null!;
    public RfidReader? Reader { get; private set; }

    private BookOutRfidScan() { }

    public BookOutRfidScan(int bookOutId, int? bookOutLineId, int tagId, int? readerId, ScanStatus status)
    {
        BookOutId = bookOutId;
        BookOutLineId = bookOutLineId;
        TagId = tagId;
        ReaderId = readerId;
        Status = status;
        ScannedAt = DateTime.UtcNow;
    }
}
