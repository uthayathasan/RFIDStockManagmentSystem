using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class BookInRepository : Repository<BookIn>, IBookInRepository
{
    public BookInRepository(RSMSDbContext context) : base(context) { }

    public async Task<BookIn?> GetWithLinesAsync(int id, CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(b => b.Lines)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public async Task<BookIn?> GetWithScansAsync(int id, CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(b => b.RfidScans)
            .ThenInclude(s => s.Tag)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public async Task<BookIn?> GetByNumberAsync(string bookInNumber, CancellationToken cancellationToken = default)
        => await _dbSet.FirstOrDefaultAsync(b => b.BookInNumber == bookInNumber, cancellationToken);
}
