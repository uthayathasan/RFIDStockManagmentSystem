using RSMS.Domain.Common;
using RSMS.Domain.ValueObjects;

namespace RSMS.Domain.Entities;

public sealed class Product : SoftDeletableEntity
{
    public string SKU { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public int? CategoryId { get; private set; }
    public string? SubCategory { get; private set; }
    public string? Brand { get; private set; }
    public string? UnitOfMeasure { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal CostPrice { get; private set; }
    public decimal? Weight { get; private set; }
    public decimal? DimensionLength { get; private set; }
    public decimal? DimensionWidth { get; private set; }
    public decimal? DimensionHeight { get; private set; }
    public string? DimensionUnit { get; private set; }
    public int ReorderLevel { get; private set; }
    public int ReorderQuantity { get; private set; }
    public int? LeadTimeDays { get; private set; }
    public bool IsActive { get; private set; } = true;
    public string? ImageUrl { get; private set; }
    public string? Barcode { get; private set; }

    // Navigation
    public ProductCategory? Category { get; private set; }
    public ICollection<RfidTag> RfidTags { get; private set; } = [];
    public ICollection<Inventory> InventoryRecords { get; private set; } = [];
    public ICollection<BookInLine> BookInLines { get; private set; } = [];
    public ICollection<BookOutLine> BookOutLines { get; private set; } = [];
    public ICollection<StockTransferLine> TransferLines { get; private set; } = [];
    public ICollection<StockAdjustmentLine> AdjustmentLines { get; private set; } = [];
    public ICollection<StockCountLine> CountLines { get; private set; } = [];
    public ICollection<PurchaseOrderLine> PurchaseOrderLines { get; private set; } = [];
    public ICollection<SalesOrderLine> SalesOrderLines { get; private set; } = [];

    private Product() { }

    public Product(
        string sku,
        string name,
        decimal unitPrice,
        decimal costPrice,
        int reorderLevel,
        int reorderQuantity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));
        if (costPrice < 0) throw new ArgumentOutOfRangeException(nameof(costPrice));

        SKU = sku.Trim().ToUpperInvariant();
        Name = name;
        UnitPrice = unitPrice;
        CostPrice = costPrice;
        ReorderLevel = reorderLevel;
        ReorderQuantity = reorderQuantity;
    }

    public void Update(
        string name,
        string? description,
        int? categoryId,
        string? subCategory,
        string? brand,
        string? unitOfMeasure,
        decimal unitPrice,
        decimal costPrice,
        decimal? weight,
        int reorderLevel,
        int reorderQuantity,
        int? leadTimeDays,
        string? imageUrl,
        string? barcode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));
        if (costPrice < 0) throw new ArgumentOutOfRangeException(nameof(costPrice));

        Name = name;
        Description = description;
        CategoryId = categoryId;
        SubCategory = subCategory;
        Brand = brand;
        UnitOfMeasure = unitOfMeasure;
        UnitPrice = unitPrice;
        CostPrice = costPrice;
        Weight = weight;
        ReorderLevel = reorderLevel;
        ReorderQuantity = reorderQuantity;
        LeadTimeDays = leadTimeDays;
        ImageUrl = imageUrl;
        Barcode = barcode;
    }

    public void SetDimensions(decimal length, decimal width, decimal height, string unit)
    {
        var dims = new Dimensions(length, width, height, unit);
        DimensionLength = dims.Length;
        DimensionWidth = dims.Width;
        DimensionHeight = dims.Height;
        DimensionUnit = dims.Unit;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
