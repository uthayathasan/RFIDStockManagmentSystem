using Microsoft.EntityFrameworkCore;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Infrastructure.Persistence.Repositories;

internal sealed class AlertRepository : Repository<Alert>, IAlertRepository
{
    public AlertRepository(RSMSDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Alert>> GetUnreadAsync(CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking()
            .Where(a => !a.IsRead)
            .OrderByDescending(a => a.TriggeredAt)
            .ToListAsync(cancellationToken);

    public async Task<int> GetUnreadCountAsync(CancellationToken cancellationToken = default)
        => await _dbSet.CountAsync(a => !a.IsRead, cancellationToken);

    public async Task MarkAllReadAsync(CancellationToken cancellationToken = default)
    {
        var unread = await _dbSet.Where(a => !a.IsRead).ToListAsync(cancellationToken);
        foreach (var alert in unread)
            alert.MarkRead();
    }
}
