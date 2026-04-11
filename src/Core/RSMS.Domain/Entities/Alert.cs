using RSMS.Domain.Common;
using RSMS.Domain.Enums;

namespace RSMS.Domain.Entities;

public sealed class Alert : BaseEntity
{
    public AlertType AlertType { get; private set; }
    public AlertSeverity Severity { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public string? EntityType { get; private set; }
    public int? EntityId { get; private set; }
    public bool IsRead { get; private set; }
    public bool IsResolved { get; private set; }
    public DateTime TriggeredAt { get; private set; }
    public DateTime? ReadAt { get; private set; }
    public DateTime? ResolvedAt { get; private set; }
    public string? ResolvedBy { get; private set; }

    private Alert() { }

    public Alert(
        AlertType alertType,
        AlertSeverity severity,
        string title,
        string message,
        string? entityType = null,
        int? entityId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        AlertType = alertType;
        Severity = severity;
        Title = title;
        Message = message;
        EntityType = entityType;
        EntityId = entityId;
        TriggeredAt = DateTime.UtcNow;
    }

    public void MarkRead()
    {
        if (IsRead) return;
        IsRead = true;
        ReadAt = DateTime.UtcNow;
    }

    public void Resolve(string resolvedBy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resolvedBy);
        if (IsResolved) return;

        IsResolved = true;
        ResolvedAt = DateTime.UtcNow;
        ResolvedBy = resolvedBy;

        if (!IsRead)
            MarkRead();
    }
}
