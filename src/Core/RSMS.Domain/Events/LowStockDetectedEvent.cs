using RSMS.Domain.Common;

namespace RSMS.Domain.Events;

public sealed class LowStockDetectedEvent(int productId, int warehouseId, int currentQuantity, int reorderLevel) : DomainEvent
{
    public int ProductId { get; } = productId;
    public int WarehouseId { get; } = warehouseId;
    public int CurrentQuantity { get; } = currentQuantity;
    public int ReorderLevel { get; } = reorderLevel;
}
