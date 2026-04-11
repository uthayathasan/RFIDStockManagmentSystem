using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class PurchaseOrderRepository : Repository<PurchaseOrder>, IPurchaseOrderRepository
{
    public PurchaseOrderRepository(RSMSDbContext context) : base(context) { }

    public async Task<PurchaseOrder?> GetWithLinesAsync(int id, CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(p => p.Lines)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<PurchaseOrder?> GetByNumberAsync(string poNumber, CancellationToken cancellationToken = default)
        => await _dbSet.FirstOrDefaultAsync(p => p.PONumber == poNumber, cancellationToken);

    public async Task<IReadOnlyList<PurchaseOrder>> GetBySupplierAsync(int supplierId, CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Where(p => p.SupplierId == supplierId)
            .ToListAsync(cancellationToken);
}
