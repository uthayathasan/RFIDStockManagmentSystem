using RSMS.Domain.Common;

namespace RSMS.Domain.Entities;

public sealed class AuditLog : BaseEntity
{
    public string EntityType { get; private set; } = string.Empty;
    public int EntityId { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string? OldValues { get; private set; }
    public string? NewValues { get; private set; }
    public string? PerformedBy { get; private set; }
    public DateTime PerformedAt { get; private set; }
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }

    private AuditLog() { }

    public AuditLog(
        string entityType,
        int entityId,
        string action,
        string? oldValues,
        string? newValues,
        string? performedBy,
        string? ipAddress,
        string? userAgent)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entityType);
        ArgumentException.ThrowIfNullOrWhiteSpace(action);

        EntityType = entityType;
        EntityId = entityId;
        Action = action;
        OldValues = oldValues;
        NewValues = newValues;
        PerformedBy = performedBy;
        PerformedAt = DateTime.UtcNow;
        IpAddress = ipAddress;
        UserAgent = userAgent;
    }
}
