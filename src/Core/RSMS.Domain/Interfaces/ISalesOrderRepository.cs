using RSMS.Domain.Entities;

namespace RSMS.Domain.Interfaces;

public interface ISalesOrderRepository : IRepository<SalesOrder>
{
    Task<SalesOrder?> GetWithLinesAsync(int id, CancellationToken cancellationToken = default);
    Task<SalesOrder?> GetByNumberAsync(string soNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SalesOrder>> GetByCustomerAsync(int customerId, CancellationToken cancellationToken = default);
}
