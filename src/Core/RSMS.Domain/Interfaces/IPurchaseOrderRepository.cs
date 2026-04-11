using RSMS.Domain.Entities;

namespace RSMS.Domain.Interfaces;

public interface IPurchaseOrderRepository : IRepository<PurchaseOrder>
{
    Task<PurchaseOrder?> GetWithLinesAsync(int id, CancellationToken cancellationToken = default);
    Task<PurchaseOrder?> GetByNumberAsync(string poNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PurchaseOrder>> GetBySupplierAsync(int supplierId, CancellationToken cancellationToken = default);
}
