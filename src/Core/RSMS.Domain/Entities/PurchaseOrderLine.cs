using RSMS.Domain.Common;

namespace RSMS.Domain.Entities;

public sealed class PurchaseOrderLine : BaseEntity
{
    public int PurchaseOrderId { get; private set; }
    public int ProductId { get; private set; }
    public int OrderedQuantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public int ReceivedQuantity { get; private set; }

    public int RemainingQuantity => Math.Max(0, OrderedQuantity - ReceivedQuantity);
    public decimal LineTotal => OrderedQuantity * UnitPrice;

    // Navigation
    public PurchaseOrder PurchaseOrder { get; private set; } = null!;
    public Product Product { get; private set; } = null!;

    private PurchaseOrderLine() { }

    public PurchaseOrderLine(int purchaseOrderId, int productId, int orderedQuantity, decimal unitPrice)
    {
        if (orderedQuantity <= 0) throw new ArgumentOutOfRangeException(nameof(orderedQuantity));
        if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));

        PurchaseOrderId = purchaseOrderId;
        ProductId = productId;
        OrderedQuantity = orderedQuantity;
        UnitPrice = unitPrice;
    }

    public void RecordReceived(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        ReceivedQuantity += quantity;
    }

    public void Update(int orderedQuantity, decimal unitPrice)
    {
        if (orderedQuantity <= 0) throw new ArgumentOutOfRangeException(nameof(orderedQuantity));
        if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));

        OrderedQuantity = orderedQuantity;
        UnitPrice = unitPrice;
    }

    public bool IsFullyReceived => ReceivedQuantity >= OrderedQuantity;
}
