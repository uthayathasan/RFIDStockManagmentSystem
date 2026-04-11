using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class LocationRepository : Repository<Location>, ILocationRepository
{
    public LocationRepository(RSMSDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Location>> GetByZoneAsync(int zoneId, CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Where(l => l.ZoneId == zoneId)
            .ToListAsync(cancellationToken);

    public async Task<Location?> GetByCodeAsync(int zoneId, string locationCode, CancellationToken cancellationToken = default)
    {
        var normalized = locationCode.Trim().ToUpperInvariant();
        return await _dbSet.FirstOrDefaultAsync(
            l => l.ZoneId == zoneId && l.LocationCode == normalized,
            cancellationToken);
    }
}
