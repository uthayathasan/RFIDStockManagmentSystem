using RSMS.Domain.Entities;

namespace RSMS.Domain.Interfaces;

public interface IAlertRepository : IRepository<Alert>
{
    Task<IReadOnlyList<Alert>> GetUnreadAsync(CancellationToken cancellationToken = default);
    Task<int> GetUnreadCountAsync(CancellationToken cancellationToken = default);
    Task MarkAllReadAsync(CancellationToken cancellationToken = default);
}
