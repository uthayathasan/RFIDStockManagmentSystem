using RSMS.Domain.Entities;

namespace RSMS.Domain.Interfaces;

public interface IRfidReaderRepository : IRepository<RfidReader>
{
    Task<IReadOnlyList<RfidReader>> GetByWarehouseAsync(int warehouseId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RfidReader>> GetStaleReadersAsync(TimeSpan threshold, CancellationToken cancellationToken = default);
}
