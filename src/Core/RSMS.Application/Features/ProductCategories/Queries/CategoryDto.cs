namespace RSMS.Application.Features.ProductCategories.Queries;

public sealed class CategoryDto
{
    public int Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public int? ParentCategoryId { get; init; }
    public string? ParentCategoryName { get; init; }
    public int ProductCount { get; init; }
    public List<CategoryDto> SubCategories { get; init; } = [];
}
