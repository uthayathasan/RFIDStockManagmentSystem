namespace RSMS.Domain.Entities;

public class ApplicationUser
{
    public string Id { get; set; } = string.Empty;
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? EmployeeId { get; set; }
    public int? WarehouseId { get; set; }
    public string? Department { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }

    // Navigation
    public Warehouse? Warehouse { get; set; }
    public ICollection<NotificationPreference> NotificationPreferences { get; set; } = [];

    public string FullName => $"{FirstName} {LastName}".Trim();

    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
