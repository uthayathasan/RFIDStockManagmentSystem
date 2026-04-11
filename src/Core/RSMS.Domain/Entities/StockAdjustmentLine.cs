using RSMS.Domain.Common;

namespace RSMS.Domain.Entities;

public sealed class StockAdjustmentLine : BaseEntity
{
    public int AdjustmentId { get; private set; }
    public int ProductId { get; private set; }
    public int? LocationId { get; private set; }
    public int QuantityBefore { get; private set; }
    public int AdjustmentQuantity { get; private set; }
    public string? Reason { get; private set; }
    public string? BatchNumber { get; private set; }

    public int QuantityAfter => QuantityBefore + AdjustmentQuantity;

    // Navigation
    public StockAdjustment Adjustment { get; private set; } = null!;
    public Product Product { get; private set; } = null!;
    public Location? Location { get; private set; }

    private StockAdjustmentLine() { }

    public StockAdjustmentLine(
        int adjustmentId,
        int productId,
        int? locationId,
        int quantityBefore,
        int adjustmentQuantity,
        string? reason,
        string? batchNumber)
    {
        if (quantityBefore < 0) throw new ArgumentOutOfRangeException(nameof(quantityBefore));

        AdjustmentId = adjustmentId;
        ProductId = productId;
        LocationId = locationId;
        QuantityBefore = quantityBefore;
        AdjustmentQuantity = adjustmentQuantity;
        Reason = reason;
        BatchNumber = batchNumber;
    }

    public void Update(int quantityBefore, int adjustmentQuantity, string? reason)
    {
        if (quantityBefore < 0) throw new ArgumentOutOfRangeException(nameof(quantityBefore));

        QuantityBefore = quantityBefore;
        AdjustmentQuantity = adjustmentQuantity;
        Reason = reason;
    }
}
