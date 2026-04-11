using RSMS.Domain.Common;
using RSMS.Domain.Enums;

namespace RSMS.Domain.Entities;

public sealed class RfidTag : AuditableEntity
{
    public string EPC { get; private set; } = string.Empty;
    public string? TID { get; private set; }
    public int? ProductId { get; private set; }
    public string? SerialNumber { get; private set; }
    public string? BatchNumber { get; private set; }
    public TagType TagType { get; private set; }
    public TagStatus Status { get; private set; }
    public DateTime? AssignedAt { get; private set; }
    public DateTime? DeactivatedAt { get; private set; }
    public DateTime? ExpiryDate { get; private set; }

    // Navigation
    public Product? Product { get; private set; }
    public ICollection<BookInRfidScan> BookInScans { get; private set; } = [];
    public ICollection<BookOutRfidScan> BookOutScans { get; private set; } = [];
    public ICollection<StockTransferRfidScan> TransferScans { get; private set; } = [];
    public ICollection<StockCountRfidScan> CountScans { get; private set; } = [];

    private RfidTag() { }

    public RfidTag(string epc, TagType tagType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(epc);

        EPC = epc.ToUpperInvariant();
        TagType = tagType;
        Status = TagStatus.Unassigned;
    }

    public void AssignToProduct(int productId, string? serialNumber, string? batchNumber)
    {
        if (Status != TagStatus.Unassigned)
            throw new InvalidOperationException($"Tag must be Unassigned to assign. Current status: {Status}.");

        ProductId = productId;
        SerialNumber = serialNumber;
        BatchNumber = batchNumber;
        Status = TagStatus.Active;
        AssignedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        if (Status == TagStatus.Deactivated)
            throw new InvalidOperationException("Tag is already deactivated.");

        Status = TagStatus.Deactivated;
        DeactivatedAt = DateTime.UtcNow;
    }

    public void MarkDamaged()
    {
        Status = TagStatus.Damaged;
        DeactivatedAt = DateTime.UtcNow;
    }

    public void MarkLost()
    {
        Status = TagStatus.Lost;
        DeactivatedAt = DateTime.UtcNow;
    }

    public void Recycle()
    {
        ProductId = null;
        SerialNumber = null;
        BatchNumber = null;
        Status = TagStatus.Recycled;
        AssignedAt = null;
        DeactivatedAt = null;
    }

    public void Reactivate()
    {
        if (Status is not (TagStatus.Deactivated or TagStatus.Recycled))
            throw new InvalidOperationException($"Tag must be Deactivated or Recycled to reactivate. Current status: {Status}.");

        Status = TagStatus.Unassigned;
        DeactivatedAt = null;
    }
}
