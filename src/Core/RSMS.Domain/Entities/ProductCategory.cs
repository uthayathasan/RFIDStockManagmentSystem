using RSMS.Domain.Common;

namespace RSMS.Domain.Entities;

public sealed class ProductCategory : AuditableEntity
{
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public int? ParentCategoryId { get; private set; }

    // Navigation
    public ProductCategory? ParentCategory { get; private set; }
    public ICollection<ProductCategory> SubCategories { get; private set; } = [];
    public ICollection<Product> Products { get; private set; } = [];

    private ProductCategory() { }

    public ProductCategory(string code, string name, int? parentCategoryId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Code = code;
        Name = name;
        ParentCategoryId = parentCategoryId;
    }

    public void Update(string code, string name, int? parentCategoryId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (parentCategoryId == Id)
            throw new InvalidOperationException("A category cannot be its own parent.");

        Code = code;
        Name = name;
        ParentCategoryId = parentCategoryId;
    }
}
