using RSMS.Domain.Common;
using RSMS.Domain.Enums;

namespace RSMS.Domain.Entities;

public sealed class StockTransferRfidScan : BaseEntity
{
    public int TransferId { get; private set; }
    public int? TransferLineId { get; private set; }
    public int TagId { get; private set; }
    public ScanType ScanType { get; private set; }
    public DateTime ScannedAt { get; private set; }
    public int? ReaderId { get; private set; }

    // Navigation
    public StockTransfer Transfer { get; private set; } = null!;
    public StockTransferLine? TransferLine { get; private set; }
    public RfidTag Tag { get; private set; } = null!;
    public RfidReader? Reader { get; private set; }

    private StockTransferRfidScan() { }

    public StockTransferRfidScan(
        int transferId,
        int? transferLineId,
        int tagId,
        ScanType scanType,
        int? readerId)
    {
        TransferId = transferId;
        TransferLineId = transferLineId;
        TagId = tagId;
        ScanType = scanType;
        ReaderId = readerId;
        ScannedAt = DateTime.UtcNow;
    }
}
