using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class SalesOrderRepository : Repository<SalesOrder>, ISalesOrderRepository
{
    public SalesOrderRepository(RSMSDbContext context) : base(context) { }

    public async Task<SalesOrder?> GetWithLinesAsync(int id, CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(s => s.Lines)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public async Task<SalesOrder?> GetByNumberAsync(string soNumber, CancellationToken cancellationToken = default)
        => await _dbSet.FirstOrDefaultAsync(s => s.SONumber == soNumber, cancellationToken);

    public async Task<IReadOnlyList<SalesOrder>> GetByCustomerAsync(int customerId, CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Where(s => s.CustomerId == customerId)
            .ToListAsync(cancellationToken);
}
