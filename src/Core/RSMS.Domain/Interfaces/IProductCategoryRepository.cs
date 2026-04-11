using RSMS.Domain.Entities;

namespace RSMS.Domain.Interfaces;

public interface IProductCategoryRepository : IRepository<ProductCategory>
{
    Task<IReadOnlyList<ProductCategory>> GetRootCategoriesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductCategory>> GetWithSubCategoriesAsync(CancellationToken cancellationToken = default);
    Task<bool> CodeExistsAsync(string code, int? excludeId = null, CancellationToken cancellationToken = default);
}
