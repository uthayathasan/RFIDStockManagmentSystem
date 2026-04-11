using RSMS.Domain.Entities;

namespace RSMS.Domain.Interfaces;

public interface ILocationRepository : IRepository<Location>
{
    Task<IReadOnlyList<Location>> GetByZoneAsync(int zoneId, CancellationToken cancellationToken = default);
    Task<Location?> GetByCodeAsync(int zoneId, string locationCode, CancellationToken cancellationToken = default);
}
