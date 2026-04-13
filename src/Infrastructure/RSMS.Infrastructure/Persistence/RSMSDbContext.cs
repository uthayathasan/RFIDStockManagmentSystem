using System.Reflection;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using RSMS.Application.Common.Interfaces;
using RSMS.Domain.Common;
using RSMS.Domain.Entities;
using RSMS.Infrastructure.Persistence.Models;
using RSMS.Infrastructure.Persistence.Identity;
using ApplicationUser = RSMS.Infrastructure.Persistence.Identity.ApplicationUser;
using ApplicationRole = RSMS.Infrastructure.Persistence.Identity.ApplicationRole;

namespace RSMS.Infrastructure.Persistence;

public class RSMSDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
{
    private readonly ICurrentUserService? _currentUserService;
    private readonly IDateTimeProvider? _dateTimeProvider;

    public RSMSDbContext(DbContextOptions<RSMSDbContext> options) : base(options)
    {
    }

    public RSMSDbContext(
        DbContextOptions<RSMSDbContext> options,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider) : base(options)
    {
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
    }

    // Master data
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Zone> Zones => Set<Zone>();
    public DbSet<Location> Locations => Set<Location>();

    // RFID
    public DbSet<RfidReader> RfidReaders => Set<RfidReader>();
    public DbSet<RfidTag> RfidTags => Set<RfidTag>();
    public DbSet<TagRead> TagReads => Set<TagRead>();

    // Inventory
    public DbSet<Inventory> Inventory => Set<Inventory>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    // Book In
    public DbSet<BookIn> BookIns => Set<BookIn>();
    public DbSet<BookInLine> BookInLines => Set<BookInLine>();
    public DbSet<BookInRfidScan> BookInRfidScans => Set<BookInRfidScan>();

    // Book Out
    public DbSet<BookOut> BookOuts => Set<BookOut>();
    public DbSet<BookOutLine> BookOutLines => Set<BookOutLine>();
    public DbSet<BookOutRfidScan> BookOutRfidScans => Set<BookOutRfidScan>();

    // Stock Transfer
    public DbSet<StockTransfer> StockTransfers => Set<StockTransfer>();
    public DbSet<StockTransferLine> StockTransferLines => Set<StockTransferLine>();
    public DbSet<StockTransferRfidScan> StockTransferRfidScans => Set<StockTransferRfidScan>();

    // Stock Adjustment
    public DbSet<StockAdjustment> StockAdjustments => Set<StockAdjustment>();
    public DbSet<StockAdjustmentLine> StockAdjustmentLines => Set<StockAdjustmentLine>();

    // Stock Count
    public DbSet<StockCount> StockCounts => Set<StockCount>();
    public DbSet<StockCountLine> StockCountLines => Set<StockCountLine>();
    public DbSet<StockCountRfidScan> StockCountRfidScans => Set<StockCountRfidScan>();

    // Orders
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderLine> PurchaseOrderLines => Set<PurchaseOrderLine>();
    public DbSet<SalesOrder> SalesOrders => Set<SalesOrder>();
    public DbSet<SalesOrderLine> SalesOrderLines => Set<SalesOrderLine>();

    // Alerts / Audit / Notifications
    public DbSet<Alert> Alerts => Set<Alert>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<NotificationPreference> NotificationPreferences => Set<NotificationPreference>();

    // Sequences
    internal DbSet<DocumentSequence> DocumentSequences => Set<DocumentSequence>();

    // Identity-side
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Domain has a POCO ApplicationUser/ApplicationRole that exists purely for
        // navigation typing. The real persistence types are the Identity-derived
        // classes in RSMS.Infrastructure.Persistence.Identity — ignore the POCOs.
        modelBuilder.Ignore<Domain.Entities.ApplicationUser>();
        modelBuilder.Ignore<Domain.Entities.ApplicationRole>();

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // Rename Identity tables to remove the "AspNet" prefix
        modelBuilder.Entity<ApplicationUser>().ToTable("Users");
        modelBuilder.Entity<ApplicationRole>().ToTable("Roles");
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<string>>().ToTable("UserRoles");
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserClaim<string>>().ToTable("UserClaims");
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserLogin<string>>().ToTable("UserLogins");
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<string>>().ToTable("UserTokens");
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>>().ToTable("RoleClaims");

        // Extended user columns
        modelBuilder.Entity<ApplicationUser>(b =>
        {
            b.Property(u => u.FirstName).HasMaxLength(100).IsRequired();
            b.Property(u => u.LastName).HasMaxLength(100).IsRequired();
            b.Property(u => u.EmployeeId).HasMaxLength(50);
            b.Property(u => u.Department).HasMaxLength(100);
            b.HasOne<Warehouse>()
                .WithMany()
                .HasForeignKey(u => u.WarehouseId)
                .OnDelete(DeleteBehavior.SetNull);
            b.HasIndex(u => u.EmployeeId).IsUnique().HasFilter("[EmployeeId] IS NOT NULL");
        });

        modelBuilder.Entity<ApplicationRole>(b =>
        {
            b.Property(r => r.Description).HasMaxLength(250);
        });
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInformation();
        var domainEntities = ChangeTracker.Entries<BaseEntity>()
            .Where(e => e.Entity.DomainEvents.Count > 0)
            .Select(e => e.Entity)
            .ToList();

        var result = await base.SaveChangesAsync(cancellationToken);

        // Clear dispatched events after successful commit
        foreach (var entity in domainEntities)
            entity.ClearDomainEvents();

        return result;
    }

    private void ApplyAuditInformation()
    {
        var now = _dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
        var user = _currentUserService?.UserName ?? _currentUserService?.UserId ?? "system";

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = now;
                    entry.Entity.CreatedBy = user;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = now;
                    entry.Entity.UpdatedBy = user;
                    break;
            }
        }

        foreach (var entry in ChangeTracker.Entries<SoftDeletableEntity>())
        {
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
                entry.Entity.DeletedAt = now;
                entry.Entity.DeletedBy = user;
            }
        }
    }
}
