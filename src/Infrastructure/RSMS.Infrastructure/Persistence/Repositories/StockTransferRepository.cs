using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class StockTransferRepository : Repository<StockTransfer>, IStockTransferRepository
{
    public StockTransferRepository(RSMSDbContext context) : base(context) { }

    public async Task<StockTransfer?> GetWithLinesAsync(int id, CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(t => t.Lines)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<StockTransfer?> GetWithScansAsync(int id, CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(t => t.RfidScans)
            .ThenInclude(s => s.Tag)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<StockTransfer?> GetByNumberAsync(string transferNumber, CancellationToken cancellationToken = default)
        => await _dbSet.FirstOrDefaultAsync(t => t.TransferNumber == transferNumber, cancellationToken);
}
