using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class InventoryRepository : Repository<Inventory>, IInventoryRepository
{
    public InventoryRepository(RSMSDbContext context) : base(context) { }

    public async Task<Inventory?> GetByProductAndLocationAsync(
        int productId,
        int warehouseId,
        int? zoneId,
        int? locationId,
        CancellationToken cancellationToken = default)
        => await _dbSet.FirstOrDefaultAsync(
            i => i.ProductId == productId
              && i.WarehouseId == warehouseId
              && i.ZoneId == zoneId
              && i.LocationId == locationId,
            cancellationToken);

    public async Task<IReadOnlyList<Inventory>> GetByWarehouseAsync(int warehouseId, CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Where(i => i.WarehouseId == warehouseId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Inventory>> GetByProductAsync(int productId, CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Include(i => i.Warehouse)
            .Include(i => i.Zone)
            .Include(i => i.Location)
            .Where(i => i.ProductId == productId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Inventory>> GetLowStockAsync(CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Include(i => i.Product)
            .Where(i => i.QuantityOnHand <= i.Product.ReorderLevel)
            .ToListAsync(cancellationToken);
}
