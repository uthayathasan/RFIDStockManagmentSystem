using RSMS.Domain.Entities;
using RSMS.Domain.Enums;

namespace RSMS.Domain.Interfaces;

public interface IRfidTagRepository : IRepository<RfidTag>
{
    Task<RfidTag?> GetByEpcAsync(string epc, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RfidTag>> GetByProductAsync(int productId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RfidTag>> GetByStatusAsync(TagStatus status, CancellationToken cancellationToken = default);
    Task<bool> EpcExistsAsync(string epc, CancellationToken cancellationToken = default);
}
