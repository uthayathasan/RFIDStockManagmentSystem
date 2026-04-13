using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class RfidReaderRepository : Repository<RfidReader>, IRfidReaderRepository
{
    public RfidReaderRepository(RSMSDbContext context) : base(context) { }

    public override async Task<RfidReader?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(r => r.Warehouse)
            .Include(r => r.Zone)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public override async Task<IReadOnlyList<RfidReader>> FindAsync(
        Expression<Func<RfidReader, bool>> predicate,
        CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Include(r => r.Warehouse)
            .Include(r => r.Zone)
            .Where(predicate)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<RfidReader>> GetByWarehouseAsync(int warehouseId, CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Include(r => r.Warehouse)
            .Include(r => r.Zone)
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
