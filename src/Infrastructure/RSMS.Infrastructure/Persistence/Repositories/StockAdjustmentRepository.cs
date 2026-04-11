using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class StockAdjustmentRepository : Repository<StockAdjustment>, IStockAdjustmentRepository
{
    public StockAdjustmentRepository(RSMSDbContext context) : base(context) { }

    public async Task<StockAdjustment?> GetWithLinesAsync(int id, CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(a => a.Lines)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    public async Task<StockAdjustment?> GetByNumberAsync(string adjustmentNumber, CancellationToken cancellationToken = default)
        => await _dbSet.FirstOrDefaultAsync(a => a.AdjustmentNumber == adjustmentNumber, cancellationToken);
}
