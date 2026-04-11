using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class StockCountRepository : Repository<StockCount>, IStockCountRepository
{
    public StockCountRepository(RSMSDbContext context) : base(context) { }

    public async Task<StockCount?> GetWithLinesAsync(int id, CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(c => c.Lines)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<StockCount?> GetWithScansAsync(int id, CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(c => c.RfidScans)
            .ThenInclude(s => s.Tag)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<StockCount?> GetByNumberAsync(string countNumber, CancellationToken cancellationToken = default)
        => await _dbSet.FirstOrDefaultAsync(c => c.CountNumber == countNumber, cancellationToken);
}
