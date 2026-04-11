using Microsoft.AspNetCore.Identity;

namespace RSMS.Infrastructure.Persistence.Identity;

public class ApplicationRole : IdentityRole
{
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationRole() { }

    public ApplicationRole(string roleName) : base(roleName) { }

    public ApplicationRole(string roleName, string? description) : base(roleName)
    {
        Description = description;
    }
}
