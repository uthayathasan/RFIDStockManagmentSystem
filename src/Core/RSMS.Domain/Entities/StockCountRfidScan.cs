using RSMS.Domain.Common;

namespace RSMS.Domain.Entities;

public sealed class StockCountRfidScan : BaseEntity
{
    public int CountId { get; private set; }
    public int? CountLineId { get; private set; }
    public int TagId { get; private set; }
    public DateTime ScannedAt { get; private set; }
    public int? ReaderId { get; private set; }
    public int ScanRound { get; private set; }

    // Navigation
    public StockCount Count { get; private set; } = null!;
    public StockCountLine? CountLine { get; private set; }
    public RfidTag Tag { get; private set; } = null!;
    public RfidReader? Reader { get; private set; }

    private StockCountRfidScan() { }

    public StockCountRfidScan(
        int countId,
        int? countLineId,
        int tagId,
        int? readerId,
        int scanRound)
    {
        if (scanRound < 1) throw new ArgumentOutOfRangeException(nameof(scanRound), "Scan round must be >= 1.");

        CountId = countId;
        CountLineId = countLineId;
        TagId = tagId;
        ReaderId = readerId;
        ScanRound = scanRound;
        ScannedAt = DateTime.UtcNow;
    }
}
