using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    public CustomerRepository(RSMSDbContext context) : base(context) { }

    public async Task<Customer?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var normalized = code.Trim().ToUpperInvariant();
        return await _dbSet.FirstOrDefaultAsync(c => c.Code == normalized, cancellationToken);
    }

    public async Task<bool> CodeExistsAsync(string code, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = code.Trim().ToUpperInvariant();
        return await _dbSet.AnyAsync(
            c => c.Code == normalized && (excludeId == null || c.Id != excludeId),
            cancellationToken);
    }
}
