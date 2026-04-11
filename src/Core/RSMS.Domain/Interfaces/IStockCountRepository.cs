using RSMS.Domain.Entities;

namespace RSMS.Domain.Interfaces;

public interface IStockCountRepository : IRepository<StockCount>
{
    Task<StockCount?> GetWithLinesAsync(int id, CancellationToken cancellationToken = default);
    Task<StockCount?> GetWithScansAsync(int id, CancellationToken cancellationToken = default);
    Task<StockCount?> GetByNumberAsync(string countNumber, CancellationToken cancellationToken = default);
}
