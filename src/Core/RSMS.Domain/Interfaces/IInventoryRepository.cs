using RSMS.Domain.Entities;

namespace RSMS.Domain.Interfaces;

public interface IInventoryRepository : IRepository<Inventory>
{
    Task<Inventory?> GetByProductAndLocationAsync(
        int productId,
        int warehouseId,
        int? zoneId,
        int? locationId,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Inventory>> GetByWarehouseAsync(int warehouseId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Inventory>> GetByProductAsync(int productId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Inventory>> GetLowStockAsync(CancellationToken cancellationToken = default);
}
