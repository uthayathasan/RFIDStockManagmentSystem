using RSMS.Domain.Common;

namespace RSMS.Domain.Entities;

public sealed class StockCountLine : BaseEntity
{
    public int CountId { get; private set; }
    public int ProductId { get; private set; }
    public int? LocationId { get; private set; }
    public int SystemQuantity { get; private set; }
    public int CountedQuantity { get; private set; }
    public int? RecountQuantity { get; private set; }
    public bool IsFlagged { get; private set; }
    public string? Notes { get; private set; }

    public int Variance => CountedQuantity - SystemQuantity;

    public decimal VariancePercentage =>
        SystemQuantity == 0
            ? (CountedQuantity == 0 ? 0m : 100m)
            : Math.Round((decimal)Variance / SystemQuantity * 100, 2);

    // Navigation
    public StockCount Count { get; private set; } = null!;
    public Product Product { get; private set; } = null!;
    public Location? Location { get; private set; }
    public ICollection<StockCountRfidScan> RfidScans { get; private set; } = [];

    private StockCountLine() { }

    public StockCountLine(int countId, int productId, int? locationId, int systemQuantity)
    {
        if (systemQuantity < 0) throw new ArgumentOutOfRangeException(nameof(systemQuantity));

        CountId = countId;
        ProductId = productId;
        LocationId = locationId;
        SystemQuantity = systemQuantity;
    }

    public void RecordCount(int countedQuantity)
    {
        if (countedQuantity < 0) throw new ArgumentOutOfRangeException(nameof(countedQuantity));
        CountedQuantity = countedQuantity;
    }

    public void RecordRecount(int recountQuantity)
    {
        if (recountQuantity < 0) throw new ArgumentOutOfRangeException(nameof(recountQuantity));
        RecountQuantity = recountQuantity;
    }

    public void Flag(string? notes = null)
    {
        IsFlagged = true;
        Notes = notes;
    }

    public void Unflag()
    {
        IsFlagged = false;
    }
}
