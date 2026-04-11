using RSMS.Domain.Entities;

namespace RSMS.Domain.Interfaces;

public interface IBookInRepository : IRepository<BookIn>
{
    Task<BookIn?> GetWithLinesAsync(int id, CancellationToken cancellationToken = default);
    Task<BookIn?> GetWithScansAsync(int id, CancellationToken cancellationToken = default);
    Task<BookIn?> GetByNumberAsync(string bookInNumber, CancellationToken cancellationToken = default);
}
