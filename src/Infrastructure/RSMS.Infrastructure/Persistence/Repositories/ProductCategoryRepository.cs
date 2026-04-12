using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class ProductCategoryRepository : Repository<ProductCategory>, IProductCategoryRepository
{
    public ProductCategoryRepository(RSMSDbContext context) : base(context) { }

    public async Task<IReadOnlyList<ProductCategory>> GetRootCategoriesAsync(CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Where(c => c.ParentCategoryId == null)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ProductCategory>> GetWithSubCategoriesAsync(CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Include(c => c.SubCategories)
                .ThenInclude(sc => sc.Products)
            .Include(c => c.Products)
            .Where(c => c.ParentCategoryId == null)
            .ToListAsync(cancellationToken);

    public async Task<bool> CodeExistsAsync(string code, int? excludeId = null, CancellationToken cancellationToken = default)
        => await _dbSet.AnyAsync(
            c => c.Code == code && (excludeId == null || c.Id != excludeId),
            cancellationToken);
}
