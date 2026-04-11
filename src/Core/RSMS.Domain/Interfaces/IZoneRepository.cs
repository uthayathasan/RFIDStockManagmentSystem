using RSMS.Domain.Entities;

namespace RSMS.Domain.Interfaces;

public interface IZoneRepository : IRepository<Zone>
{
    Task<IReadOnlyList<Zone>> GetByWarehouseAsync(int warehouseId, CancellationToken cancellationToken = default);
    Task<Zone?> GetWithLocationsAsync(int id, CancellationToken cancellationToken = default);
}
