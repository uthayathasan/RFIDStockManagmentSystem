using RSMS.Domain.Common;

namespace RSMS.Domain.Entities;

public sealed class BookOutLine : BaseEntity
{
    public int BookOutId { get; private set; }
    public int ProductId { get; private set; }
    public int RequestedQuantity { get; private set; }
    public int PickedQuantity { get; private set; }
    public int PackedQuantity { get; private set; }
    public int ShippedQuantity { get; private set; }
    public int? FromLocationId { get; private set; }
    public string? BatchNumber { get; private set; }
    public string? Notes { get; private set; }

    // Navigation
    public BookOut BookOut { get; private set; } = null!;
    public Product Product { get; private set; } = null!;
    public Location? FromLocation { get; private set; }
    public ICollection<BookOutRfidScan> RfidScans { get; private set; } = [];

    private BookOutLine() { }

    public BookOutLine(
        int bookOutId,
        int productId,
        int requestedQuantity,
        int? fromLocationId,
        string? batchNumber,
        string? notes)
    {
        if (requestedQuantity <= 0) throw new ArgumentOutOfRangeException(nameof(requestedQuantity));

        BookOutId = bookOutId;
        ProductId = productId;
        RequestedQuantity = requestedQuantity;
        FromLocationId = fromLocationId;
        BatchNumber = batchNumber;
        Notes = notes;
    }

    public void RecordPicked(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        PickedQuantity += quantity;
    }

    public void RecordPacked(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        PackedQuantity += quantity;
    }

    public void RecordShipped(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        ShippedQuantity += quantity;
    }

    public void Update(int requestedQuantity, int? fromLocationId, string? batchNumber, string? notes)
    {
        if (requestedQuantity <= 0) throw new ArgumentOutOfRangeException(nameof(requestedQuantity));

        RequestedQuantity = requestedQuantity;
        FromLocationId = fromLocationId;
        BatchNumber = batchNumber;
        Notes = notes;
    }

    public bool IsFullyPicked => PickedQuantity >= RequestedQuantity;

    public int OutstandingPickQuantity => Math.Max(0, RequestedQuantity - PickedQuantity);
}
