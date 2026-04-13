using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Enums;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class RfidTagRepository : Repository<RfidTag>, IRfidTagRepository
{
    public RfidTagRepository(RSMSDbContext context) : base(context) { }

    public override async Task<IReadOnlyList<RfidTag>> FindAsync(
        Expression<Func<RfidTag, bool>> predicate,
        CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Include(t => t.Product)
            .Where(predicate)
            .ToListAsync(cancellationToken);

    public async Task<RfidTag?> GetByEpcAsync(string epc, CancellationToken cancellationToken = default)
    {
        var normalized = epc.Trim().ToUpperInvariant();
        return await _dbSet
            .Include(t => t.Product)
            .FirstOrDefaultAsync(t => t.EPC == normalized, cancellationToken);
    }

    public async Task<IReadOnlyList<RfidTag>> GetByProductAsync(int productId, CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Where(t => t.ProductId == productId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<RfidTag>> GetByStatusAsync(TagStatus status, CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Where(t => t.Status == status)
            .ToListAsync(cancellationToken);

    public async Task<bool> EpcExistsAsync(string epc, CancellationToken cancellationToken = default)
    {
        var normalized = epc.Trim().ToUpperInvariant();
        return await _dbSet.AnyAsync(t => t.EPC == normalized, cancellationToken);
    }
}
