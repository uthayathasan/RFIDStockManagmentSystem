using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class ZoneRepository : Repository<Zone>, IZoneRepository
{
    public ZoneRepository(RSMSDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Zone>> GetByWarehouseAsync(int warehouseId, CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Include(z => z.Locations)
            .Where(z => z.WarehouseId == warehouseId)
            .ToListAsync(cancellationToken);

    public async Task<Zone?> GetWithLocationsAsync(int id, CancellationToken cancellationToken = default)
        => await _dbSet
            .Include(z => z.Locations)
            .FirstOrDefaultAsync(z => z.Id == id, cancellationToken);
}
