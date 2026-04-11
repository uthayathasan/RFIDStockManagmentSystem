using RSMS.Domain.Entities;

namespace RSMS.Domain.Interfaces;

public interface IAuditLogRepository : IRepository<AuditLog>
{
    Task<IReadOnlyList<AuditLog>> GetByEntityAsync(string entityType, int entityId, CancellationToken cancellationToken = default);
}
