using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class SupplierRepository : Repository<Supplier>, ISupplierRepository
{
    public SupplierRepository(RSMSDbContext context) : base(context) { }

    public async Task<Supplier?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var normalized = code.Trim().ToUpperInvariant();
        return await _dbSet.FirstOrDefaultAsync(s => s.Code == normalized, cancellationToken);
    }

    public async Task<bool> CodeExistsAsync(string code, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = code.Trim().ToUpperInvariant();
        return await _dbSet.AnyAsync(
            s => s.Code == normalized && (excludeId == null || s.Id != excludeId),
            cancellationToken);
    }
}
