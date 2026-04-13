using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RSMS.Domain.Entities;
using RSMS.Domain.Enums;
using ApplicationUser = RSMS.Infrastructure.Persistence.Identity.ApplicationUser;
using ApplicationRole = RSMS.Infrastructure.Persistence.Identity.ApplicationRole;

namespace RSMS.Infrastructure.Persistence.Seed;

/// <summary>
/// Idempotent startup seeding for roles, the default admin user, and a small
/// set of master data so the system is usable end-to-end on a fresh database.
/// Each section is gated by an existence check, so calling this on every boot
/// is safe.
/// </summary>
public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DataSeeder");
        var dbContext = services.GetRequiredService<RSMSDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<ApplicationRole>>();

        await dbContext.Database.MigrateAsync();

        await SeedRolesAsync(roleManager, logger);
        await SeedAdminUserAsync(userManager, logger);
        await SeedWarehouseAsync(dbContext, logger);
        await SeedSuppliersAsync(dbContext, logger);
        await SeedCustomersAsync(dbContext, logger);
        await SeedProductCategoriesAndProductsAsync(dbContext, logger);
        await SeedRfidReadersAsync(dbContext, logger);
        await SeedRfidTagsAsync(dbContext, logger);
        await SeedInventoryAsync(dbContext, logger);
        await SeedTagReadsAsync(dbContext, logger);
        await SeedStockMovementsAsync(dbContext, logger);
    }

    // ----- Roles -----

    private static readonly (string Name, string Description)[] DefaultRoles =
    {
        ("Admin",            "Full system access including user and role management"),
        ("WarehouseManager", "Manages warehouse operations, approvals, and reporting"),
        ("Supervisor",       "Supervises floor operations and creates documents"),
        ("Operator",         "Performs scanning and operational tasks"),
        ("Viewer",           "Read-only access to dashboards and reports")
    };

    private static async Task SeedRolesAsync(RoleManager<ApplicationRole> roleManager, ILogger logger)
    {
        foreach (var (name, description) in DefaultRoles)
        {
            if (await roleManager.RoleExistsAsync(name))
                continue;

            var result = await roleManager.CreateAsync(new ApplicationRole(name, description));
            if (!result.Succeeded)
                throw new InvalidOperationException(
                    $"Failed to create role '{name}': {string.Join("; ", result.Errors.Select(e => e.Description))}");
            logger.LogInformation("Seeded role {Role}", name);
        }
    }

    // ----- Admin user -----

    private const string AdminEmail = "admin@rsms.com";
    private const string AdminPassword = "Admin@123";

    private static async Task SeedAdminUserAsync(UserManager<ApplicationUser> userManager, ILogger logger)
    {
        if (await userManager.FindByEmailAsync(AdminEmail) is not null)
            return;

        var admin = new ApplicationUser
        {
            UserName = AdminEmail,
            Email = AdminEmail,
            FirstName = "System",
            LastName = "Administrator",
            EmployeeId = "EMP-0001",
            Department = "IT",
            EmailConfirmed = true,
            IsActive = true
        };

        var result = await userManager.CreateAsync(admin, AdminPassword);
        if (!result.Succeeded)
            throw new InvalidOperationException(
                $"Failed to create admin user: {string.Join("; ", result.Errors.Select(e => e.Description))}");

        await userManager.AddToRoleAsync(admin, "Admin");
        logger.LogInformation("Seeded admin user {Email}", AdminEmail);
    }

    // ----- Warehouse / zones / locations -----

    private static async Task SeedWarehouseAsync(RSMSDbContext context, ILogger logger)
    {
        if (await context.Warehouses.IgnoreQueryFilters().AnyAsync())
            return;

        var warehouse = new Warehouse("WH-001", "Main Distribution Centre", capacity: 100_000);
        warehouse.Update(
            name: "Main Distribution Centre",
            address: "1 Logistics Way",
            city: "Birmingham",
            country: "United Kingdom",
            capacity: 100_000,
            managerName: "Default Manager",
            contactPhone: "+44 121 000 0000");

        context.Warehouses.Add(warehouse);
        await context.SaveChangesAsync();

        var zoneSpecs = new (string Code, ZoneType Type, int Capacity)[]
        {
            ("RCV", ZoneType.Receiving, 10_000),
            ("STG", ZoneType.Storage,   60_000),
            ("PCK", ZoneType.PickFace,  10_000),
            ("SHP", ZoneType.Shipping,  10_000),
            ("QTN", ZoneType.Quarantine, 5_000),
            ("RTN", ZoneType.Returns,    5_000)
        };

        foreach (var (code, type, capacity) in zoneSpecs)
        {
            var zone = new Zone(warehouse.Id, code, type, capacity);
            zone.Update(code, type, $"{type} zone", capacity);
            context.Zones.Add(zone);
        }
        await context.SaveChangesAsync();

        var storageZone = await context.Zones.SingleAsync(z => z.WarehouseId == warehouse.Id && z.ZoneCode == "STG");
        for (var aisle = 1; aisle <= 2; aisle++)
        {
            for (var rack = 1; rack <= 3; rack++)
            {
                for (var shelf = 1; shelf <= 2; shelf++)
                {
                    var code = $"A{aisle:00}-R{rack:00}-S{shelf:00}";
                    context.Locations.Add(new Location(storageZone.Id, code, LocationType.Rack, maxCapacity: 100));
                }
            }
        }
        await context.SaveChangesAsync();

        logger.LogInformation("Seeded warehouse {Code} with {ZoneCount} zones and {LocationCount} locations",
            warehouse.Code, zoneSpecs.Length, 12);
    }

    // ----- Suppliers -----

    private static async Task SeedSuppliersAsync(RSMSDbContext context, ILogger logger)
    {
        if (await context.Suppliers.IgnoreQueryFilters().AnyAsync())
            return;

        var suppliers = new[]
        {
            ("SUP-001", "Acme Industrial Supplies",  "John Smith",   "john@acme.example",   "+44 20 0000 1001", "London",     "United Kingdom", 7),
            ("SUP-002", "Globex Components",         "Sarah Lee",    "sarah@globex.example","+44 20 0000 1002", "Manchester", "United Kingdom", 14),
            ("SUP-003", "Initech Logistics",         "Peter Gibbons","peter@initech.example","+1 415 555 0103", "San Jose",   "USA",            21),
            ("SUP-004", "Soylent Trading Co",        "Lina Park",    "lina@soylent.example","+81 3 0000 1004",  "Tokyo",      "Japan",          30),
            ("SUP-005", "Umbrella Distributors",     "Albert Wesker","albert@umbrella.example","+49 30 0000 1005","Berlin",   "Germany",        10)
        };

        foreach (var (code, name, contact, email, phone, city, country, leadTime) in suppliers)
        {
            var supplier = new Supplier(code, name);
            supplier.Update(
                name: name,
                contactPerson: contact,
                email: email,
                phone: phone,
                address: null,
                city: city,
                country: country,
                taxId: null,
                paymentTerms: "Net 30",
                leadTimeDays: leadTime,
                rating: 4.0m);
            context.Suppliers.Add(supplier);
        }
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} suppliers", suppliers.Length);
    }

    // ----- Customers -----

    private static async Task SeedCustomersAsync(RSMSDbContext context, ILogger logger)
    {
        if (await context.Customers.IgnoreQueryFilters().AnyAsync())
            return;

        var customers = new[]
        {
            ("CUS-001", "Northwind Traders",     "Nancy Davolio", "nancy@northwind.example",   "+44 20 0000 2001", "London",   "United Kingdom"),
            ("CUS-002", "Contoso Retail",        "Maria Anders",  "maria@contoso.example",     "+1 312 555 0202",  "Chicago",  "USA"),
            ("CUS-003", "Fabrikam Wholesale",    "Hanna Moos",    "hanna@fabrikam.example",    "+49 30 0000 2003", "Berlin",   "Germany")
        };

        foreach (var (code, name, contact, email, phone, city, country) in customers)
        {
            var customer = new Customer(code, name);
            customer.Update(
                name: name,
                contactPerson: contact,
                email: email,
                phone: phone,
                address: null,
                city: city,
                country: country,
                creditLimit: 50_000m,
                paymentTerms: "Net 30");
            context.Customers.Add(customer);
        }
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} customers", customers.Length);
    }

    // ----- Product categories + 50 products -----

    private static async Task SeedProductCategoriesAndProductsAsync(RSMSDbContext context, ILogger logger)
    {
        if (await context.Products.IgnoreQueryFilters().AnyAsync())
            return;

        var categorySpecs = new (string Code, string Name)[]
        {
            ("ELEC", "Electronics"),
            ("TOOL", "Tools"),
            ("OFFC", "Office Supplies"),
            ("FOOD", "Food & Beverage"),
            ("APPR", "Apparel")
        };

        var categories = new List<ProductCategory>();
        foreach (var (code, name) in categorySpecs)
        {
            var category = new ProductCategory(code, name);
            categories.Add(category);
            context.ProductCategories.Add(category);
        }
        await context.SaveChangesAsync();

        var random = new Random(42);
        for (var i = 1; i <= 50; i++)
        {
            var category = categories[(i - 1) % categories.Count];
            var sku = $"{category.Code}-{i:0000}";
            var name = $"{category.Name} Item {i:00}";
            var costPrice = Math.Round((decimal)(random.NextDouble() * 90 + 10), 2);
            var unitPrice = Math.Round(costPrice * 1.4m, 2);

            var product = new Product(
                sku: sku,
                name: name,
                unitPrice: unitPrice,
                costPrice: costPrice,
                reorderLevel: 20,
                reorderQuantity: 100);

            product.Update(
                name: name,
                description: $"Auto-seeded sample {name}",
                categoryId: category.Id,
                subCategory: null,
                brand: "RSMS Sample",
                unitOfMeasure: "EA",
                unitPrice: unitPrice,
                costPrice: costPrice,
                weight: Math.Round((decimal)(random.NextDouble() * 5 + 0.1), 2),
                reorderLevel: 20,
                reorderQuantity: 100,
                leadTimeDays: 7,
                imageUrl: null,
                barcode: $"BAR{i:000000}");

            context.Products.Add(product);
        }
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Categories} categories and {Products} products",
            categorySpecs.Length, 50);
    }

    // ----- RFID Readers (8 readers across warehouse zones) -----

    private static async Task SeedRfidReadersAsync(RSMSDbContext context, ILogger logger)
    {
        if (await context.RfidReaders.AnyAsync())
            return;

        var warehouse = await context.Warehouses.IgnoreQueryFilters().FirstAsync();
        var zones = await context.Zones.IgnoreQueryFilters()
            .Where(z => z.WarehouseId == warehouse.Id)
            .ToListAsync();

        var receivingZone = zones.First(z => z.ZoneType == ZoneType.Receiving);
        var storageZone = zones.First(z => z.ZoneType == ZoneType.Storage);
        var shippingZone = zones.First(z => z.ZoneType == ZoneType.Shipping);

        var readerSpecs = new[]
        {
            // 2 Fixed Portal readers at Receiving zone dock doors
            (Serial: "ZBR-FX9600-001", Type: ReaderType.FixedPortal, ZoneId: (int?)receivingZone.Id,
             Mfg: "Zebra", Model: "FX9600", Ip: "192.168.1.101", Port: 5084, Antennas: 4),
            (Serial: "ZBR-FX9600-002", Type: ReaderType.FixedPortal, ZoneId: (int?)receivingZone.Id,
             Mfg: "Zebra", Model: "FX9600", Ip: "192.168.1.102", Port: 5084, Antennas: 4),

            // 2 Fixed Portal readers at Shipping zone dock doors
            (Serial: "ZBR-FX9600-003", Type: ReaderType.FixedPortal, ZoneId: (int?)shippingZone.Id,
             Mfg: "Zebra", Model: "FX9600", Ip: "192.168.1.103", Port: 5084, Antennas: 4),
            (Serial: "ZBR-FX9600-004", Type: ReaderType.FixedPortal, ZoneId: (int?)shippingZone.Id,
             Mfg: "Zebra", Model: "FX9600", Ip: "192.168.1.104", Port: 5084, Antennas: 4),

            // 2 Conveyor readers in Storage zone
            (Serial: "IMP-R700-001", Type: ReaderType.Conveyor, ZoneId: (int?)storageZone.Id,
             Mfg: "Impinj", Model: "Speedway R700", Ip: "192.168.1.111", Port: 5084, Antennas: 4),
            (Serial: "IMP-R700-002", Type: ReaderType.Conveyor, ZoneId: (int?)storageZone.Id,
             Mfg: "Impinj", Model: "Speedway R700", Ip: "192.168.1.112", Port: 5084, Antennas: 4),

            // 1 Ceiling reader in main Storage zone
            (Serial: "TM-IZAR-001", Type: ReaderType.Ceiling, ZoneId: (int?)storageZone.Id,
             Mfg: "ThingMagic", Model: "IZAR 4-Port", Ip: "192.168.1.121", Port: 5084, Antennas: 4),

            // 1 Handheld reader (warehouse-level, no fixed zone)
            (Serial: "ZBR-MC3390R-001", Type: ReaderType.Handheld, ZoneId: (int?)null,
             Mfg: "Zebra", Model: "MC3390xR", Ip: "192.168.1.131", Port: 5084, Antennas: 1),
        };

        var now = DateTime.UtcNow;
        var random = new Random(100);

        foreach (var spec in readerSpecs)
        {
            var reader = new RfidReader(warehouse.Id, spec.Type, spec.Serial, spec.Antennas);
            reader.Update(spec.ZoneId, spec.Type, spec.Mfg, spec.Model, spec.Ip, spec.Port, spec.Antennas);
            reader.RecordHeartbeat(); // sets Status = Online, LastHeartbeat = UtcNow
            context.RfidReaders.Add(reader);

            // Spread the heartbeats over the last 2 minutes so they look realistic
            var secondsAgo = random.Next(5, 120);
            context.Entry(reader).Property(r => r.LastHeartbeat).CurrentValue = now.AddSeconds(-secondsAgo);
        }

        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} RFID readers", readerSpecs.Length);
    }

    // ----- RFID Tags (200 tags assigned to 50 products) -----

    private static async Task SeedRfidTagsAsync(RSMSDbContext context, ILogger logger)
    {
        if (await context.RfidTags.AnyAsync())
            return;

        var products = await context.Products.IgnoreQueryFilters()
            .OrderBy(p => p.Id)
            .ToListAsync();

        var random = new Random(200);
        var now = DateTime.UtcNow;
        var tagIndex = 0;

        // 200 tags total: 180 Active, 10 Deactivated, 5 Damaged, 5 Lost
        // 50 products x 4 tags each = 200
        const int totalTags = 200;
        const int activeCount = 180;
        const int deactivatedCount = 10;
        const int damagedCount = 5;
        // remaining 5 = lost

        for (var p = 0; p < products.Count; p++)
        {
            var product = products[p];

            for (var t = 0; t < 4; t++)
            {
                tagIndex++;
                var epc = $"3034257BF400B780{tagIndex:D8}";
                var serialNumber = $"SN-{product.SKU}-{(t + 1):D3}";
                var batchNumber = $"BATCH-2026-{(p + 1):D3}";

                var tag = new RfidTag(epc, TagType.Passive);

                if (tagIndex <= activeCount)
                {
                    // Active tag — assigned to product with historical date
                    tag.AssignToProduct(product.Id, serialNumber, batchNumber);
                    context.RfidTags.Add(tag);

                    var daysAgo = random.Next(1, 180);
                    context.Entry(tag).Property(x => x.AssignedAt).CurrentValue = now.AddDays(-daysAgo);
                }
                else if (tagIndex <= activeCount + deactivatedCount)
                {
                    // Deactivated tag — was assigned then deactivated
                    tag.AssignToProduct(product.Id, serialNumber, batchNumber);
                    tag.Deactivate();
                    context.RfidTags.Add(tag);

                    var deactivatedDaysAgo = random.Next(1, 30);
                    var assignedDaysAgo = deactivatedDaysAgo + random.Next(30, 150);
                    context.Entry(tag).Property(x => x.AssignedAt).CurrentValue = now.AddDays(-assignedDaysAgo);
                    context.Entry(tag).Property(x => x.DeactivatedAt).CurrentValue = now.AddDays(-deactivatedDaysAgo);
                }
                else if (tagIndex <= activeCount + deactivatedCount + damagedCount)
                {
                    // Damaged tag
                    tag.AssignToProduct(product.Id, serialNumber, batchNumber);
                    tag.MarkDamaged();
                    context.RfidTags.Add(tag);

                    var damagedDaysAgo = random.Next(1, 20);
                    var assignedDaysAgo = damagedDaysAgo + random.Next(30, 150);
                    context.Entry(tag).Property(x => x.AssignedAt).CurrentValue = now.AddDays(-assignedDaysAgo);
                    context.Entry(tag).Property(x => x.DeactivatedAt).CurrentValue = now.AddDays(-damagedDaysAgo);
                }
                else
                {
                    // Lost tag
                    tag.AssignToProduct(product.Id, serialNumber, batchNumber);
                    tag.MarkLost();
                    context.RfidTags.Add(tag);

                    var lostDaysAgo = random.Next(1, 15);
                    var assignedDaysAgo = lostDaysAgo + random.Next(30, 150);
                    context.Entry(tag).Property(x => x.AssignedAt).CurrentValue = now.AddDays(-assignedDaysAgo);
                    context.Entry(tag).Property(x => x.DeactivatedAt).CurrentValue = now.AddDays(-lostDaysAgo);
                }
            }
        }

        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} RFID tags ({Active} active, {Deactivated} deactivated, {Damaged} damaged, {Lost} lost)",
            totalTags, activeCount, deactivatedCount, damagedCount, totalTags - activeCount - deactivatedCount - damagedCount);
    }

    // ----- Inventory records (50 products in warehouse storage zone) -----

    private static async Task SeedInventoryAsync(RSMSDbContext context, ILogger logger)
    {
        if (await context.Inventory.AnyAsync())
            return;

        var products = await context.Products.IgnoreQueryFilters()
            .OrderBy(p => p.Id)
            .ToListAsync();
        var warehouse = await context.Warehouses.IgnoreQueryFilters().FirstAsync();
        var storageZone = await context.Zones.IgnoreQueryFilters()
            .FirstAsync(z => z.WarehouseId == warehouse.Id && z.ZoneType == ZoneType.Storage);
        var locations = await context.Locations.IgnoreQueryFilters()
            .Where(l => l.ZoneId == storageZone.Id)
            .OrderBy(l => l.Id)
            .ToListAsync();

        var random = new Random(300);

        for (var i = 0; i < products.Count; i++)
        {
            var product = products[i];
            var location = locations[i % locations.Count];

            var inventory = new Inventory(product.Id, warehouse.Id, storageZone.Id, location.Id);

            int quantity;
            if (i < 3)
            {
                // Critically low stock (well below reorder level of 20)
                quantity = random.Next(1, 6);
            }
            else if (i < 8)
            {
                // Low stock (at or just below reorder level of 20)
                quantity = random.Next(8, 21);
            }
            else
            {
                // Normal stock levels
                quantity = random.Next(50, 501);
            }

            inventory.AddStock(quantity);

            // ~20% of products have some reserved quantity
            if (i % 5 == 0 && quantity > 10)
            {
                var reserveAmount = random.Next(1, Math.Min(quantity / 4, 50) + 1);
                inventory.Reserve(reserveAmount);
            }

            context.Inventory.Add(inventory);
        }

        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} inventory records ({LowStock} at/below reorder level)",
            products.Count, 8);
    }

    // ----- Tag Reads (500 recent reads over last 7 days) -----

    private static async Task SeedTagReadsAsync(RSMSDbContext context, ILogger logger)
    {
        if (await context.TagReads.AnyAsync())
            return;

        var readers = await context.RfidReaders.ToListAsync();
        var activeTags = await context.RfidTags
            .Where(t => t.Status == TagStatus.Active)
            .ToListAsync();
        var inactiveTags = await context.RfidTags
            .Where(t => t.Status != TagStatus.Active && t.Status != TagStatus.Unassigned)
            .ToListAsync();

        var random = new Random(400);
        var now = DateTime.UtcNow;
        const int totalReads = 500;

        for (var i = 0; i < totalReads; i++)
        {
            // 90% reads from active tags, 10% from inactive (deactivated/damaged/lost)
            RfidTag tag;
            int maxDaysAgo;

            if (inactiveTags.Count > 0 && random.NextDouble() < 0.10)
            {
                // Inactive tag — reads are older (3-7 days ago)
                tag = inactiveTags[random.Next(inactiveTags.Count)];
                maxDaysAgo = random.Next(3, 8);
            }
            else
            {
                // Active tag — reads are more recent (0-7 days ago, weighted toward recent)
                tag = activeTags[random.Next(activeTags.Count)];
                maxDaysAgo = random.Next(0, 8);
            }

            var reader = readers[random.Next(readers.Count)];

            // Warehouse operating hours: 6am-10pm
            var daysAgo = maxDaysAgo;
            var hour = random.Next(6, 22);
            var minute = random.Next(0, 60);
            var second = random.Next(0, 60);
            var scannedAt = now.Date.AddDays(-daysAgo)
                .AddHours(hour)
                .AddMinutes(minute)
                .AddSeconds(second);

            // Realistic RSSI: -30 dBm (very close) to -70 dBm (far/weak)
            var rssi = Math.Round(-(decimal)(random.NextDouble() * 40 + 30), 1);

            // Antenna port: 1 to reader's antenna count
            var antennaPort = random.Next(1, reader.AntennaCount + 1);

            var tagRead = new TagRead(
                epc: tag.EPC,
                readerId: reader.Id,
                tagId: tag.Id,
                readerSerialNumber: reader.SerialNumber,
                antennaPort: antennaPort,
                rssi: rssi,
                scannedAt: scannedAt);

            context.TagReads.Add(tagRead);
        }

        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} tag reads over the last 7 days", totalReads);
    }

    // ----- Stock Movements (100 historical movements over last 30 days) -----

    private static async Task SeedStockMovementsAsync(RSMSDbContext context, ILogger logger)
    {
        if (await context.StockMovements.AnyAsync())
            return;

        var products = await context.Products.IgnoreQueryFilters()
            .OrderBy(p => p.Id)
            .ToListAsync();
        var warehouse = await context.Warehouses.IgnoreQueryFilters().FirstAsync();
        var storageZone = await context.Zones.IgnoreQueryFilters()
            .FirstAsync(z => z.WarehouseId == warehouse.Id && z.ZoneType == ZoneType.Storage);
        var receivingZone = await context.Zones.IgnoreQueryFilters()
            .FirstAsync(z => z.WarehouseId == warehouse.Id && z.ZoneType == ZoneType.Receiving);
        var shippingZone = await context.Zones.IgnoreQueryFilters()
            .FirstAsync(z => z.WarehouseId == warehouse.Id && z.ZoneType == ZoneType.Shipping);
        var locations = await context.Locations.IgnoreQueryFilters()
            .Where(l => l.ZoneId == storageZone.Id)
            .OrderBy(l => l.Id)
            .ToListAsync();
        var activeTags = await context.RfidTags
            .Where(t => t.Status == TagStatus.Active)
            .ToListAsync();

        var random = new Random(500);
        var now = DateTime.UtcNow;

        // Movement type distribution: 40 Inbound, 30 Outbound, 15 Transfer, 10 Return, 5 Adjustment
        var movementTypes = new List<MovementType>();
        movementTypes.AddRange(Enumerable.Repeat(MovementType.Inbound, 40));
        movementTypes.AddRange(Enumerable.Repeat(MovementType.Outbound, 30));
        movementTypes.AddRange(Enumerable.Repeat(MovementType.Transfer, 15));
        movementTypes.AddRange(Enumerable.Repeat(MovementType.Return, 10));
        movementTypes.AddRange(Enumerable.Repeat(MovementType.Adjustment, 5));

        // Shuffle the list for realistic ordering
        for (var i = movementTypes.Count - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);
            (movementTypes[i], movementTypes[j]) = (movementTypes[j], movementTypes[i]);
        }

        var recordedByNames = new[] { "System Administrator", "John Smith", "Sarah Lee", "Peter Gibbons" };
        var poCounter = 1;
        var soCounter = 1;
        var trfCounter = 1;

        for (var i = 0; i < 100; i++)
        {
            var movementType = movementTypes[i];
            var product = products[random.Next(products.Count)];
            var quantity = random.Next(1, 51);
            var daysAgo = random.Next(0, 30);
            var hour = random.Next(6, 22);
            var movementDate = now.Date.AddDays(-daysAgo).AddHours(hour).AddMinutes(random.Next(0, 60));

            // Pick appropriate zone based on movement type
            int? zoneId = movementType switch
            {
                MovementType.Inbound => receivingZone.Id,
                MovementType.Outbound => shippingZone.Id,
                MovementType.Transfer => storageZone.Id,
                MovementType.Return => receivingZone.Id,
                MovementType.Adjustment => storageZone.Id,
                _ => storageZone.Id
            };

            var location = locations[random.Next(locations.Count)];
            var locationId = movementType is MovementType.Inbound or MovementType.Outbound
                ? (int?)null
                : location.Id;

            // Pick a tag if available for this product
            var productTags = activeTags.Where(t => t.ProductId == product.Id).ToList();
            int? tagId = productTags.Count > 0
                ? productTags[random.Next(productTags.Count)].Id
                : null;

            // Generate reference number based on movement type
            var referenceNumber = movementType switch
            {
                MovementType.Inbound => $"PO-2026{random.Next(1000, 9999):D4}-{poCounter++:D3}",
                MovementType.Outbound => $"SO-2026{random.Next(1000, 9999):D4}-{soCounter++:D3}",
                MovementType.Transfer => $"TRF-2026{random.Next(1000, 9999):D4}-{trfCounter++:D3}",
                MovementType.Return => $"RTN-2026{random.Next(1000, 9999):D4}",
                MovementType.Adjustment => $"ADJ-2026{random.Next(1000, 9999):D4}",
                _ => null
            };

            var recordedBy = recordedByNames[random.Next(recordedByNames.Length)];

            var notes = movementType switch
            {
                MovementType.Inbound => "Goods received from supplier",
                MovementType.Outbound => "Goods dispatched to customer",
                MovementType.Transfer => "Inter-zone stock transfer",
                MovementType.Return => "Customer return processed",
                MovementType.Adjustment => "Stock adjustment — cycle count correction",
                _ => null
            };

            var movement = new StockMovement(
                productId: product.Id,
                warehouseId: warehouse.Id,
                zoneId: zoneId,
                locationId: locationId,
                tagId: tagId,
                movementType: movementType,
                quantity: quantity,
                referenceNumber: referenceNumber,
                referenceId: null,
                recordedBy: recordedBy,
                movementDate: movementDate,
                notes: notes);

            context.StockMovements.Add(movement);
        }

        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} stock movements (40 inbound, 30 outbound, 15 transfer, 10 return, 5 adjustment)", 100);
    }
}
