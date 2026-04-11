using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class RfidReaderRepository : Repository<RfidReader>, IRfidReaderRepository
{
    public RfidReaderRepository(RSMSDbContext context) : base(context) { }

    public async Task<IReadOnlyList<RfidReader>> GetByWarehouseAsync(int warehouseId, CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Where(r => r.WarehouseId == warehouseId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<RfidReader>> GetStaleReadersAsync(TimeSpan threshold, CancellationToken cancellationToken = default)
    {
        var cutoff = DateTime.UtcNow - threshold;
        return await _dbSet.AsNoTracking()
            .Where(r => r.LastHeartbeat == null || r.LastHeartbeat < cutoff)
            .ToListAsync(cancellationToken);
    }
}
