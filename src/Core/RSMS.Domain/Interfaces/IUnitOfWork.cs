namespace RSMS.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IProductRepository Products { get; }
    IProductCategoryRepository ProductCategories { get; }
    ISupplierRepository Suppliers { get; }
    ICustomerRepository Customers { get; }
    IWarehouseRepository Warehouses { get; }
    IZoneRepository Zones { get; }
    ILocationRepository Locations { get; }
    IRfidTagRepository RfidTags { get; }
    IRfidReaderRepository RfidReaders { get; }
    ITagReadRepository TagReads { get; }
    IInventoryRepository Inventory { get; }
    IBookInRepository BookIns { get; }
    IBookOutRepository BookOuts { get; }
    IStockTransferRepository StockTransfers { get; }
    IStockAdjustmentRepository StockAdjustments { get; }
    IStockCountRepository StockCounts { get; }
    IPurchaseOrderRepository PurchaseOrders { get; }
    ISalesOrderRepository SalesOrders { get; }
    IAlertRepository Alerts { get; }
    IAuditLogRepository AuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
