using RSMS.Domain.Entities;

namespace RSMS.Domain.Interfaces;

public interface ITagReadRepository : IRepository<TagRead>
{
    Task<IReadOnlyList<TagRead>> GetByEpcAsync(string epc, int maxResults = 50, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TagRead>> GetByReaderAsync(int readerId, int maxResults = 100, CancellationToken cancellationToken = default);
    Task<TagRead?> GetLatestByEpcAsync(string epc, CancellationToken cancellationToken = default);
}
