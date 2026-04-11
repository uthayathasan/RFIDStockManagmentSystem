using RSMS.Domain.Common;
using RSMS.Domain.Enums;

namespace RSMS.Domain.Entities;

public sealed class NotificationPreference : BaseEntity
{
    public string UserId { get; private set; } = string.Empty;
    public AlertType AlertType { get; private set; }
    public bool EmailEnabled { get; private set; }
    public bool PushEnabled { get; private set; }
    public bool InAppEnabled { get; private set; } = true;

    // Navigation
    public ApplicationUser User { get; private set; } = null!;

    private NotificationPreference() { }

    public NotificationPreference(string userId, AlertType alertType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        UserId = userId;
        AlertType = alertType;
        InAppEnabled = true;
    }

    public void Update(bool emailEnabled, bool pushEnabled, bool inAppEnabled)
    {
        EmailEnabled = emailEnabled;
        PushEnabled = pushEnabled;
        InAppEnabled = inAppEnabled;
    }
}
