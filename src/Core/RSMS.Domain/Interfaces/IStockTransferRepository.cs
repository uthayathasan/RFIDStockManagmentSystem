using RSMS.Domain.Entities;

namespace RSMS.Domain.Interfaces;

public interface IStockTransferRepository : IRepository<StockTransfer>
{
    Task<StockTransfer?> GetWithLinesAsync(int id, CancellationToken cancellationToken = default);
    Task<StockTransfer?> GetWithScansAsync(int id, CancellationToken cancellationToken = default);
    Task<StockTransfer?> GetByNumberAsync(string transferNumber, CancellationToken cancellationToken = default);
}
