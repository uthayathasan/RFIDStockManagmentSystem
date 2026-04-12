using MediatR;

namespace RSMS.Application.Features.Products.Commands.UpdateProduct;

public sealed class UpdateProductCommand : IRequest
{
    public int Id { get; set; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public int? CategoryId { get; init; }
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
    public bool IsActive { get; init; } = true;
    public string? ImageUrl { get; init; }
    public string? Barcode { get; init; }
}
