using RSMS.Domain.Common;
using RSMS.Domain.Enums;

namespace RSMS.Domain.Entities;

public sealed class RfidReader : AuditableEntity
{
    public int WarehouseId { get; private set; }
    public int? ZoneId { get; private set; }
    public ReaderType ReaderType { get; private set; }
    public string SerialNumber { get; private set; } = string.Empty;
    public string? Manufacturer { get; private set; }
    public string? Model { get; private set; }
    public string? IpAddress { get; private set; }
    public int? Port { get; private set; }
    public int AntennaCount { get; private set; }
    public ReaderStatus Status { get; private set; }
    public DateTime? LastHeartbeat { get; private set; }

    // Navigation
    public Warehouse Warehouse { get; private set; } = null!;
    public Zone? Zone { get; private set; }

    private RfidReader() { }

    public RfidReader(
        int warehouseId,
        ReaderType readerType,
        string serialNumber,
        int antennaCount)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serialNumber);
        if (antennaCount <= 0) throw new ArgumentOutOfRangeException(nameof(antennaCount));

        WarehouseId = warehouseId;
        ReaderType = readerType;
        SerialNumber = serialNumber;
        AntennaCount = antennaCount;
        Status = ReaderStatus.Offline;
    }

    public void Update(
        int? zoneId,
        ReaderType readerType,
        string? manufacturer,
        string? model,
        string? ipAddress,
        int? port,
        int antennaCount)
    {
        if (antennaCount <= 0) throw new ArgumentOutOfRangeException(nameof(antennaCount));

        ZoneId = zoneId;
        ReaderType = readerType;
        Manufacturer = manufacturer;
        Model = model;
        IpAddress = ipAddress;
        Port = port;
        AntennaCount = antennaCount;
    }

    public void RecordHeartbeat()
    {
        LastHeartbeat = DateTime.UtcNow;
        if (Status != ReaderStatus.Online)
            Status = ReaderStatus.Online;
    }

    public void MarkOffline()
    {
        Status = ReaderStatus.Offline;
    }

    public void MarkMaintenance()
    {
        Status = ReaderStatus.Maintenance;
    }

    public void MarkError()
    {
        Status = ReaderStatus.Error;
    }

    public bool IsStale(TimeSpan threshold)
    {
        if (LastHeartbeat is null) return true;
        return DateTime.UtcNow - LastHeartbeat.Value > threshold;
    }
}
