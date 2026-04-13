using RSMS.Domain.Interfaces;
using RSMS.Infrastructure.Persistence.Repositories;

namespace RSMS.Infrastructure.Persistence;

internal sealed class UnitOfWork : IUnitOfWork
{
    private readonly RSMSDbContext _context;
    private bool _disposed;

    private IProductRepository? _products;
    private IProductCategoryRepository? _productCategories;
    private ISupplierRepository? _suppliers;
    private ICustomerRepository? _customers;
    private IWarehouseRepository? _warehouses;
    private IZoneRepository? _zones;
    private ILocationRepository? _locations;
    private IRfidTagRepository? _rfidTags;
    private IRfidReaderRepository? _rfidReaders;
    private ITagReadRepository? _tagReads;
    private IInventoryRepository? _inventory;
    private IBookInRepository? _bookIns;
    private IBookOutRepository? _bookOuts;
    private IStockTransferRepository? _stockTransfers;
    private IStockAdjustmentRepository? _stockAdjustments;
    private IStockCountRepository? _stockCounts;
    private IPurchaseOrderRepository? _purchaseOrders;
    private ISalesOrderRepository? _salesOrders;
    private IAlertRepository? _alerts;
    private IAuditLogRepository? _auditLogs;

    public UnitOfWork(RSMSDbContext context)
    {
        _context = context;
    }

    public IProductRepository Products => _products ??= new ProductRepository(_context);
    public IProductCategoryRepository ProductCategories => _productCategories ??= new ProductCategoryRepository(_context);
    public ISupplierRepository Suppliers => _suppliers ??= new SupplierRepository(_context);
    public ICustomerRepository Customers => _customers ??= new CustomerRepository(_context);
    public IWarehouseRepository Warehouses => _warehouses ??= new WarehouseRepository(_context);
    public IZoneRepository Zones => _zones ??= new ZoneRepository(_context);
    public ILocationRepository Locations => _locations ??= new LocationRepository(_context);
    public IRfidTagRepository RfidTags => _rfidTags ??= new RfidTagRepository(_context);
    public IRfidReaderRepository RfidReaders => _rfidReaders ??= new RfidReaderRepository(_context);
    public ITagReadRepository TagReads => _tagReads ??= new TagReadRepository(_context);
    public IInventoryRepository Inventory => _inventory ??= new InventoryRepository(_context);
    public IBookInRepository BookIns => _bookIns ??= new BookInRepository(_context);
    public IBookOutRepository BookOuts => _bookOuts ??= new BookOutRepository(_context);
    public IStockTransferRepository StockTransfers => _stockTransfers ??= new StockTransferRepository(_context);
    public IStockAdjustmentRepository StockAdjustments => _stockAdjustments ??= new StockAdjustmentRepository(_context);
    public IStockCountRepository StockCounts => _stockCounts ??= new StockCountRepository(_context);
    public IPurchaseOrderRepository PurchaseOrders => _purchaseOrders ??= new PurchaseOrderRepository(_context);
    public ISalesOrderRepository SalesOrders => _salesOrders ??= new SalesOrderRepository(_context);
    public IAlertRepository Alerts => _alerts ??= new AlertRepository(_context);
    public IAuditLogRepository AuditLogs => _auditLogs ??= new AuditLogRepository(_context);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);

    public void Dispose()
    {
        if (_disposed) return;
        _context.Dispose();
        _disposed = true;
    }
}
