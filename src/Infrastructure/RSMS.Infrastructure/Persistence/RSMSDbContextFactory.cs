using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace RSMS.Infrastructure.Persistence;

/// <summary>
/// Design-time factory used by `dotnet ef` tooling. Reads the connection string
/// from the API project's appsettings.json so migrations always target the same
/// database the running app uses. The RSMS_DESIGNTIME_CONNECTION environment
/// variable can override it for one-off migrations against a different DB.
/// </summary>
public sealed class RSMSDbContextFactory : IDesignTimeDbContextFactory<RSMSDbContext>
{
    public RSMSDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("RSMS_DESIGNTIME_CONNECTION")
            ?? LoadFromApiAppSettings()
            ?? throw new InvalidOperationException(
                "No design-time connection string found. Set RSMS_DESIGNTIME_CONNECTION " +
                "or ensure src/Presentation/RSMS.API/appsettings.json contains " +
                "ConnectionStrings:DefaultConnection.");

        var options = new DbContextOptionsBuilder<RSMSDbContext>()
            .UseSqlServer(connectionString, sql =>
                sql.MigrationsAssembly(typeof(RSMSDbContext).Assembly.FullName))
            .Options;

        return new RSMSDbContext(options);
    }

    private static string? LoadFromApiAppSettings()
    {
        // Walk up from the Infrastructure project directory to the repo root,
        // then locate the API project's appsettings.json.
        var current = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (current is not null)
        {
            var apiSettings = Path.Combine(current.FullName, "src", "Presentation", "RSMS.API", "appsettings.json");
            if (File.Exists(apiSettings))
            {
                var config = new ConfigurationBuilder()
                    .AddJsonFile(apiSettings, optional: false)
                    .Build();
                return config.GetConnectionString("DefaultConnection");
            }
            current = current.Parent;
        }
        return null;
    }
}
