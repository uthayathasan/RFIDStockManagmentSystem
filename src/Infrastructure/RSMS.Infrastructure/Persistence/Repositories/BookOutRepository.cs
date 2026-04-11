using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class BookOutRepository : Repository<BookOut>, IBookOutRepository
{
    public BookOutRepository(RSMSDbContext context) : base(context) { }

    public async Task<BookOut?> GetWithLinesAsync(int id, CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(b => b.Lines)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public async Task<BookOut?> GetWithScansAsync(int id, CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(b => b.RfidScans)
            .ThenInclude(s => s.Tag)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public async Task<BookOut?> GetByNumberAsync(string bookOutNumber, CancellationToken cancellationToken = default)
        => await _dbSet.FirstOrDefaultAsync(b => b.BookOutNumber == bookOutNumber, cancellationToken);
}
