using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class WarehouseRepository : Repository<Warehouse>, IWarehouseRepository
{
    public WarehouseRepository(RSMSDbContext context) : base(context) { }

    public override async Task<IReadOnlyList<Warehouse>> FindAsync(
        System.Linq.Expressions.Expression<Func<Warehouse, bool>> predicate,
        CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Include(w => w.Zones)
            .Where(predicate)
            .ToListAsync(cancellationToken);

    public async Task<Warehouse?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var normalized = code.Trim().ToUpperInvariant();
        return await _dbSet.FirstOrDefaultAsync(w => w.Code == normalized, cancellationToken);
    }

    public async Task<Warehouse?> GetWithZonesAsync(int id, CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(w => w.Zones)
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

    public async Task<bool> CodeExistsAsync(string code, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = code.Trim().ToUpperInvariant();
        return await _dbSet.AnyAsync(
            w => w.Code == normalized && (excludeId == null || w.Id != excludeId),
            cancellationToken);
    }
}
