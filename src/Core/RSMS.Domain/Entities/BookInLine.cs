using RSMS.Domain.Common;

namespace RSMS.Domain.Entities;

public sealed class BookInLine : BaseEntity
{
    public int BookInId { get; private set; }
    public int ProductId { get; private set; }
    public int ExpectedQuantity { get; private set; }
    public int ReceivedQuantity { get; private set; }
    public int DamagedQuantity { get; private set; }
    public int RejectedQuantity { get; private set; }
    public int? LocationId { get; private set; }
    public string? BatchNumber { get; private set; }
    public DateTime? ExpiryDate { get; private set; }
    public string? Notes { get; private set; }

    // Navigation
    public BookIn BookIn { get; private set; } = null!;
    public Product Product { get; private set; } = null!;
    public Location? Location { get; private set; }
    public ICollection<BookInRfidScan> RfidScans { get; private set; } = [];

    private BookInLine() { }

    public BookInLine(
        int bookInId,
        int productId,
        int expectedQuantity,
        int? locationId,
        string? batchNumber,
        DateTime? expiryDate,
        string? notes)
    {
        if (expectedQuantity <= 0) throw new ArgumentOutOfRangeException(nameof(expectedQuantity));

        BookInId = bookInId;
        ProductId = productId;
        ExpectedQuantity = expectedQuantity;
        LocationId = locationId;
        BatchNumber = batchNumber;
        ExpiryDate = expiryDate;
        Notes = notes;
    }

    public void RecordReceived(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        ReceivedQuantity += quantity;
    }

    public void RecordDamaged(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        DamagedQuantity += quantity;
    }

    public void RecordRejected(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        RejectedQuantity += quantity;
    }

    public void Update(int expectedQuantity, int? locationId, string? batchNumber, DateTime? expiryDate, string? notes)
    {
        if (expectedQuantity <= 0) throw new ArgumentOutOfRangeException(nameof(expectedQuantity));

        ExpectedQuantity = expectedQuantity;
        LocationId = locationId;
        BatchNumber = batchNumber;
        ExpiryDate = expiryDate;
        Notes = notes;
    }

    public bool IsFullyReceived => ReceivedQuantity >= ExpectedQuantity;

    public int OutstandingQuantity => Math.Max(0, ExpectedQuantity - ReceivedQuantity);
}
