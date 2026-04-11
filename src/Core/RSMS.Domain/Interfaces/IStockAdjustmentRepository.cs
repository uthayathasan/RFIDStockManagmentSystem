using RSMS.Domain.Entities;

namespace RSMS.Domain.Interfaces;

public interface IStockAdjustmentRepository : IRepository<StockAdjustment>
{
    Task<StockAdjustment?> GetWithLinesAsync(int id, CancellationToken cancellationToken = default);
    Task<StockAdjustment?> GetByNumberAsync(string adjustmentNumber, CancellationToken cancellationToken = default);
}
