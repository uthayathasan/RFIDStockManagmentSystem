using RSMS.Domain.Common;

namespace RSMS.Domain.Entities;

public sealed class SalesOrderLine : BaseEntity
{
    public int SalesOrderId { get; private set; }
    public int ProductId { get; private set; }
    public int OrderedQuantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public int PickedQuantity { get; private set; }
    public int ShippedQuantity { get; private set; }

    public decimal LineTotal => OrderedQuantity * UnitPrice;

    // Navigation
    public SalesOrder SalesOrder { get; private set; } = null!;
    public Product Product { get; private set; } = null!;

    private SalesOrderLine() { }

    public SalesOrderLine(int salesOrderId, int productId, int orderedQuantity, decimal unitPrice)
    {
        if (orderedQuantity <= 0) throw new ArgumentOutOfRangeException(nameof(orderedQuantity));
        if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));

        SalesOrderId = salesOrderId;
        ProductId = productId;
        OrderedQuantity = orderedQuantity;
        UnitPrice = unitPrice;
    }

    public void RecordPicked(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        PickedQuantity += quantity;
    }

    public void RecordShipped(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        ShippedQuantity += quantity;
    }

    public void Update(int orderedQuantity, decimal unitPrice)
    {
        if (orderedQuantity <= 0) throw new ArgumentOutOfRangeException(nameof(orderedQuantity));
        if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));

        OrderedQuantity = orderedQuantity;
        UnitPrice = unitPrice;
    }

    public bool IsFullyPicked => PickedQuantity >= OrderedQuantity;
    public bool IsFullyShipped => ShippedQuantity >= OrderedQuantity;
}
