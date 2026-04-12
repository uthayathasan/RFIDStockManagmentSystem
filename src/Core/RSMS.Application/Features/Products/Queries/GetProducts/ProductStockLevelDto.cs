namespace RSMS.Application.Features.Products.Queries.GetProducts;

public sealed class ProductStockLevelDto
{
    public int WarehouseId { get; init; }
    public string WarehouseName { get; init; } = string.Empty;
    public string? ZoneName { get; init; }
    public string? LocationCode { get; init; }
    public int QuantityOnHand { get; init; }
    public int QuantityReserved { get; init; }
    public int QuantityAvailable { get; init; }
    public DateTime? LastCountedAt { get; init; }
}
