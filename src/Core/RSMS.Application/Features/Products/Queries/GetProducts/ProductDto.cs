namespace RSMS.Application.Features.Products.Queries.GetProducts;

public sealed class ProductDto
{
    public int Id { get; init; }
    public string SKU { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public int? CategoryId { get; init; }
    public string? CategoryName { get; init; }
    public string? SubCategory { get; init; }
    public string? Brand { get; init; }
    public string? UnitOfMeasure { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal CostPrice { get; init; }
    public decimal? Weight { get; init; }
    public decimal? DimensionLength { get; init; }
    public decimal? DimensionWidth { get; init; }
    public decimal? DimensionHeight { get; init; }
    public string? DimensionUnit { get; init; }
    public int ReorderLevel { get; init; }
    public int ReorderQuantity { get; init; }
    public int? LeadTimeDays { get; init; }
    public bool IsActive { get; init; }
    public string? ImageUrl { get; init; }
    public string? Barcode { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}
