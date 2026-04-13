using RSMS.Domain.Common;

namespace RSMS.Domain.Entities;

public sealed class TagRead : BaseEntity
{
    public string EPC { get; private set; } = string.Empty;
    public int? ReaderId { get; private set; }
    public int? TagId { get; private set; }
    public string? ReaderSerialNumber { get; private set; }
    public int? AntennaPort { get; private set; }
    public decimal? RSSI { get; private set; }
    public DateTime ScannedAt { get; private set; }

    // Navigation
    public RfidReader? Reader { get; private set; }
    public RfidTag? Tag { get; private set; }

    private TagRead() { }

    public TagRead(
        string epc,
        int? readerId,
        int? tagId,
        string? readerSerialNumber,
        int? antennaPort,
        decimal? rssi,
        DateTime scannedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(epc);

        EPC = epc.ToUpperInvariant();
        ReaderId = readerId;
        TagId = tagId;
        ReaderSerialNumber = readerSerialNumber;
        AntennaPort = antennaPort;
        RSSI = rssi;
        ScannedAt = scannedAt;
    }
}
