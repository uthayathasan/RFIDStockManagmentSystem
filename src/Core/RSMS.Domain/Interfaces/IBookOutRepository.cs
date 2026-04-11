using RSMS.Domain.Entities;

namespace RSMS.Domain.Interfaces;

public interface IBookOutRepository : IRepository<BookOut>
{
    Task<BookOut?> GetWithLinesAsync(int id, CancellationToken cancellationToken = default);
    Task<BookOut?> GetWithScansAsync(int id, CancellationToken cancellationToken = default);
    Task<BookOut?> GetByNumberAsync(string bookOutNumber, CancellationToken cancellationToken = default);
}
