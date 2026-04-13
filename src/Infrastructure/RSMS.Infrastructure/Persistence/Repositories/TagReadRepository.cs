using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class TagReadRepository : Repository<TagRead>, ITagReadRepository
{
    public TagReadRepository(RSMSDbContext context) : base(context) { }

    public async Task<IReadOnlyList<TagRead>> GetByEpcAsync(string epc, int maxResults = 50, CancellationToken cancellationToken = default)
    {
        var normalized = epc.Trim().ToUpperInvariant();
        return await _dbSet.AsNoTracking()
            .Where(r => r.EPC == normalized)
            .OrderByDescending(r => r.ScannedAt)
            .Take(maxResults)
            .Include(r => r.Reader)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TagRead>> GetByReaderAsync(int readerId, int maxResults = 100, CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Where(r => r.ReaderId == readerId)
            .OrderByDescending(r => r.ScannedAt)
            .Take(maxResults)
            .Include(r => r.Tag)
            .ToListAsync(cancellationToken);

    public async Task<TagRead?> GetLatestByEpcAsync(string epc, CancellationToken cancellationToken = default)
    {
        var normalized = epc.Trim().ToUpperInvariant();
        return await _dbSet.AsNoTracking()
            .Where(r => r.EPC == normalized)
            .OrderByDescending(r => r.ScannedAt)
            .Include(r => r.Reader)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
