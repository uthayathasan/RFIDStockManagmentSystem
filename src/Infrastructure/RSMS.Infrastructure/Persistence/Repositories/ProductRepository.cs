using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(RSMSDbContext context) : base(context) { }

    public override async Task<IReadOnlyList<Product>> FindAsync(
        Expression<Func<Product, bool>> predicate,
        CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Include(p => p.Category)
            .Where(predicate)
            .ToListAsync(cancellationToken);

    public override async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Include(p => p.Category)
            .ToListAsync(cancellationToken);

    public async Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        var normalized = sku.Trim().ToUpperInvariant();
        return await _dbSet
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.SKU == normalized, cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllAsync(cancellationToken);

        var term = $"%{searchTerm.Trim()}%";
        return await _dbSet
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => EF.Functions.Like(p.SKU, term)
                     || EF.Functions.Like(p.Name, term)
                     || (p.Barcode != null && EF.Functions.Like(p.Barcode, term)))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> GetByCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.CategoryId == categoryId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Product>> GetLowStockProductsAsync(CancellationToken cancellationToken = default)
    {
        var productTotals = await _context.Inventory
            .AsNoTracking()
            .GroupBy(i => i.ProductId)
            .Select(g => new { ProductId = g.Key, Total = g.Sum(i => i.QuantityOnHand) })
            .ToListAsync(cancellationToken);

        var belowReorder = productTotals
            .Where(pt => pt.Total >= 0)
            .ToDictionary(pt => pt.ProductId, pt => pt.Total);

        var products = await _dbSet.AsNoTracking().ToListAsync(cancellationToken);
        return products
            .Where(p => belowReorder.TryGetValue(p.Id, out var total)
                        ? total <= p.ReorderLevel
                        : p.ReorderLevel > 0)
            .ToList();
    }

    public async Task<bool> SkuExistsAsync(string sku, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = sku.Trim().ToUpperInvariant();
        return await _dbSet.AnyAsync(
            p => p.SKU == normalized && (excludeId == null || p.Id != excludeId),
            cancellationToken);
    }
}
