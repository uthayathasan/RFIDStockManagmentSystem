# RFID Stock Management System (RSMS) — Claude Code Instructions

## PROJECT IDENTITY

- **Name**: RFID Stock Management System (RSMS)
- **Type**: Enterprise-grade warehouse stock management with RFID integration
- **Architecture**: Clean Architecture (Onion Architecture)
- **Frontend**: Angular 18+ with Angular Material / Tailwind CSS
- **Backend**: ASP.NET Core 8 Web API (C#)
- **Database**: Microsoft SQL Server 2022
- **ORM**: Entity Framework Core 8
- **Auth**: ASP.NET Core Identity + JWT Bearer Tokens
- **Real-time**: SignalR for live RFID events and dashboard updates

---

## PROGRESS TRACKER

### Phase 1 — Foundation
- [x] ~~1. Create solution structure and all projects~~ (2026-04-10)
- [x] ~~2. Set up Domain layer (base entities, enums, value objects)~~ (2026-04-10)
- [x] ~~3. Set up Infrastructure layer (DbContext, configurations, migrations)~~ (2026-04-11)
- [x] ~~4. Set up API layer (Program.cs, middleware, Swagger)~~ (2026-04-11)
- [x] ~~5. Set up Angular project with layout shell (sidebar, header, routing)~~ (2026-04-11)
- [x] ~~6. Implement Authentication (Identity, JWT, login page)~~ (2026-04-11) — backend only; login page lands with Angular shell
- [x] ~~7. Seed database with sample data~~ (2026-04-11)

### Phase 2 — Core Master Data
- [x] ~~8. Products module (full CRUD, both backend + frontend)~~ (2026-04-12)
- [x] ~~9. Suppliers module~~ (2026-04-12)
- [x] ~~10. Customers module~~ (2026-04-12)
- [x] ~~11. Warehouses, Zones, Locations module~~ (2026-04-12)
- [x] ~~12. Shared data table component~~ (2026-04-11)

### Phase 3 — RFID Foundation
- [x] ~~13. RFID Tags module (register, assign, deactivate)~~ (2026-04-13)
- [x] ~~14. RFID Readers module (CRUD, status monitoring)~~ (2026-04-13)
- [x] ~~15. Tag Reads ingestion endpoint~~ (2026-04-13)
- [x] ~~16. SignalR hub setup~~ (2026-04-13)

### Phase 4 — Core Operations
- [ ] 17. Book In module (full workflow with RFID scanning)
- [ ] 18. Book Out module (full workflow with RFID scanning)
- [ ] 19. Stock Transfer module (full workflow)
- [ ] 20. Inventory module (stock views)

### Phase 5 — Stock Control
- [ ] 21. Stock Adjustment module
- [ ] 22. Stock Count module
- [ ] 23. Purchase Orders module
- [ ] 24. Sales Orders module

### Phase 6 — Intelligence & Monitoring
- [ ] 25. Dashboard module (KPIs, charts, real-time updates)
- [ ] 26. Alerts module (auto-generation, notification)
- [ ] 27. Reports module (all report types with export)
- [ ] 28. Audit Log module

### Phase 7 — Polish
- [ ] 29. Settings / Admin module
- [ ] 30. Role-based access enforcement throughout
- [ ] 31. Error handling review
- [ ] 32. Performance optimization (indexes, eager loading review)
- [ ] 33. Documentation

---

## TABLE OF CONTENTS

1. [Solution Structure](#solution-structure)
2. [Clean Architecture Rules](#clean-architecture-rules)
3. [Domain Model](#domain-model)
4. [Database Design](#database-design)
5. [Backend Implementation](#backend-implementation)
6. [Frontend Implementation](#frontend-implementation)
7. [Module Specifications](#module-specifications)
8. [Coding Standards](#coding-standards)
9. [Error Handling & Logging](#error-handling--logging)
10. [Security](#security)
11. [Testing Strategy](#testing-strategy)
12. [DevOps & Deployment](#devops--deployment)

---

## SOLUTION STRUCTURE

```
RSMS/
├── src/
│   ├── Core/
│   │   ├── RSMS.Domain/                    # Entities, Value Objects, Enums, Domain Events, Interfaces
│   │   └── RSMS.Application/               # Use Cases, DTOs, Validators, Mappings, Interfaces
│   ├── Infrastructure/
│   │   ├── RSMS.Infrastructure/             # EF Core, Repositories, External Services, SignalR
│   │   └── RSMS.Infrastructure.Identity/    # ASP.NET Identity, JWT, Auth Services
│   ├── Presentation/
│   │   ├── RSMS.API/                        # Controllers, Middleware, Filters, Program.cs
│   │   └── RSMS.Web/                        # Angular 18 SPA
│   └── Shared/
│       └── RSMS.Shared/                     # Cross-cutting: Constants, Helpers, Extensions
├── tests/
│   ├── RSMS.Domain.Tests/
│   ├── RSMS.Application.Tests/
│   ├── RSMS.Infrastructure.Tests/
│   ├── RSMS.API.Tests/
│   └── RSMS.Web.Tests/                      # Cypress / Karma+Jasmine
├── docs/
├── scripts/
├── docker-compose.yml
├── RSMS.sln
└── claude.md                                # THIS FILE
```

### Angular Frontend Structure

```
RSMS.Web/
├── src/
│   ├── app/
│   │   ├── core/                            # Singleton services, guards, interceptors, models
│   │   │   ├── auth/
│   │   │   │   ├── services/
│   │   │   │   │   ├── auth.service.ts
│   │   │   │   │   └── token.service.ts
│   │   │   │   ├── guards/
│   │   │   │   │   ├── auth.guard.ts
│   │   │   │   │   └── role.guard.ts
│   │   │   │   ├── interceptors/
│   │   │   │   │   ├── jwt.interceptor.ts
│   │   │   │   │   └── error.interceptor.ts
│   │   │   │   └── models/
│   │   │   ├── services/
│   │   │   │   ├── signalr.service.ts
│   │   │   │   ├── notification.service.ts
│   │   │   │   └── loading.service.ts
│   │   │   ├── models/
│   │   │   │   ├── api-response.model.ts
│   │   │   │   ├── pagination.model.ts
│   │   │   │   └── enums.ts
│   │   │   └── core.module.ts
│   │   ├── shared/                          # Reusable components, pipes, directives
│   │   │   ├── components/
│   │   │   │   ├── data-table/
│   │   │   │   ├── confirm-dialog/
│   │   │   │   ├── page-header/
│   │   │   │   ├── status-badge/
│   │   │   │   ├── search-filter/
│   │   │   │   └── file-upload/
│   │   │   ├── pipes/
│   │   │   ├── directives/
│   │   │   └── shared.module.ts
│   │   ├── layout/                          # Shell layout
│   │   │   ├── main-layout/
│   │   │   ├── sidebar/
│   │   │   ├── header/
│   │   │   └── footer/
│   │   ├── features/                        # Lazy-loaded feature modules
│   │   │   ├── dashboard/
│   │   │   ├── products/
│   │   │   ├── warehouses/
│   │   │   ├── rfid-management/
│   │   │   ├── book-in/
│   │   │   ├── book-out/
│   │   │   ├── stock-transfer/
│   │   │   ├── stock-adjustment/
│   │   │   ├── stock-count/
│   │   │   ├── inventory/
│   │   │   ├── purchase-orders/
│   │   │   ├── suppliers/
│   │   │   ├── reports/
│   │   │   ├── alerts/
│   │   │   ├── audit-log/
│   │   │   └── settings/
│   │   ├── app.component.ts
│   │   ├── app.config.ts
│   │   └── app.routes.ts
│   ├── assets/
│   ├── environments/
│   └── styles/
│       ├── _variables.scss
│       ├── _mixins.scss
│       ├── _theme.scss
│       └── styles.scss
├── angular.json
├── tsconfig.json
└── package.json
```

---

## CLEAN ARCHITECTURE RULES

These rules are **non-negotiable**. Every file must respect the dependency flow.

### Dependency Flow (Inward Only)
```
API → Application → Domain
Infrastructure → Application → Domain
```

### Layer Responsibilities

#### RSMS.Domain (Innermost — Zero Dependencies)
- Entity classes (with behavior, not anemic)
- Value Objects (e.g., EPC, SKU, Address, Quantity)
- Domain Enums
- Domain Events
- Repository interfaces (IProductRepository, IInventoryRepository, etc.)
- Domain service interfaces
- Specification pattern base classes
- **NO** NuGet references except pure .NET BCL
- **NO** reference to EF Core, ASP.NET, or any infrastructure

#### RSMS.Application (Use Cases)
- References only: RSMS.Domain, RSMS.Shared
- CQRS pattern: Commands and Queries separated
- MediatR for command/query dispatching
- FluentValidation for input validation
- AutoMapper profiles for Entity ↔ DTO mapping
- Application service interfaces (IEmailService, IRfidReaderService, IReportService)
- DTOs (Request/Response models)
- Custom application exceptions

```
Application/
├── Common/
│   ├── Behaviors/                  # MediatR pipeline behaviors
│   │   ├── ValidationBehavior.cs
│   │   ├── LoggingBehavior.cs
│   │   └── PerformanceBehavior.cs
│   ├── Exceptions/
│   ├── Interfaces/
│   ├── Mappings/
│   └── Models/
│       ├── PaginatedList.cs
│       └── Result.cs
├── Features/
│   ├── Products/
│   │   ├── Commands/
│   │   │   ├── CreateProduct/
│   │   │   │   ├── CreateProductCommand.cs
│   │   │   │   ├── CreateProductCommandHandler.cs
│   │   │   │   └── CreateProductCommandValidator.cs
│   │   │   ├── UpdateProduct/
│   │   │   └── DeleteProduct/
│   │   ├── Queries/
│   │   │   ├── GetProducts/
│   │   │   │   ├── GetProductsQuery.cs
│   │   │   │   ├── GetProductsQueryHandler.cs
│   │   │   │   └── ProductDto.cs
│   │   │   ├── GetProductById/
│   │   │   └── SearchProducts/
│   │   └── EventHandlers/
│   ├── BookIn/
│   ├── BookOut/
│   ├── StockTransfer/
│   ├── StockAdjustment/
│   ├── StockCount/
│   ├── Inventory/
│   ├── Dashboard/
│   ├── RfidManagement/
│   ├── PurchaseOrders/
│   ├── Suppliers/
│   ├── Reports/
│   └── Alerts/
```

#### RSMS.Infrastructure (Outermost)
- References: RSMS.Application, RSMS.Domain
- EF Core DbContext and configurations
- Repository implementations
- SignalR hubs
- External service implementations (RFID reader integration, email, etc.)
- Database migrations
- Seeding

#### RSMS.API (Presentation)
- References: RSMS.Application (never Domain directly for handlers)
- Thin controllers — delegate to MediatR
- Middleware (exception handling, correlation IDs, request logging)
- API versioning
- Swagger/OpenAPI documentation

---

## DOMAIN MODEL

### Core Entities

```csharp
// All entities inherit from:
public abstract class BaseEntity
{
    public int Id { get; protected set; }
}

public abstract class AuditableEntity : BaseEntity
{
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

public abstract class SoftDeletableEntity : AuditableEntity
{
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }
}
```

### Entity List

1. **Product** — SKU, Name, Description, Category, SubCategory, Brand, UnitOfMeasure, UnitPrice, CostPrice, Weight, Dimensions, ReorderLevel, ReorderQuantity, LeadTimeDays, IsActive, ImageUrl, Barcode
2. **ProductCategory** — Code, Name, ParentCategoryId (self-referencing hierarchy)
3. **Supplier** — Code, Name, ContactPerson, Email, Phone, Address, City, Country, TaxId, PaymentTerms, LeadTimeDays, Rating, IsActive
4. **Warehouse** — Code, Name, Address, City, Country, Capacity, ManagerName, ContactPhone, IsActive
5. **Zone** — WarehouseId, ZoneCode, ZoneType (enum: Receiving, Storage, Shipping, Quarantine, Returns, Staging, PickFace), Description, Capacity, IsActive
6. **Location** — ZoneId, LocationCode (e.g., A-01-03-02 = Aisle-Rack-Shelf-Bin), LocationType (enum: Rack, Bin, Floor, Pallet), MaxCapacity, IsActive
7. **RfidReader** — WarehouseId, ZoneId, ReaderType, SerialNumber, Manufacturer, Model, IpAddress, Port, AntennaCount, Status, LastHeartbeat
8. **RfidTag** — EPC (Value Object), TID, ProductId, SerialNumber, BatchNumber, TagType, Status, AssignedAt, DeactivatedAt, ExpiryDate
9. **Inventory** — ProductId, WarehouseId, ZoneId, LocationId, QuantityOnHand, QuantityReserved, QuantityAvailable (computed), LastCountedAt
10. **BookIn (GoodsReceipt)** — BookInNumber (auto-generated: BIN-YYYYMMDD-XXXX), PurchaseOrderId, SupplierId, WarehouseId, ReceivingZoneId, Status (Draft/Pending/InProgress/Completed/Cancelled), ReceivedBy, ReceivedAt, Notes, TotalItems, TotalQuantity
11. **BookInLine** — BookInId, ProductId, ExpectedQuantity, ReceivedQuantity, DamagedQuantity, RejectedQuantity, LocationId, BatchNumber, ExpiryDate, Notes
12. **BookInRfidScan** — BookInId, BookInLineId, TagId, ScannedAt, ReaderId, Status (Accepted/Rejected/Duplicate)
13. **BookOut (GoodsIssue)** — BookOutNumber (auto-generated: BOUT-YYYYMMDD-XXXX), SalesOrderNumber, CustomerId, WarehouseId, ShippingZoneId, Status, PickedBy, PackedBy, ShippedBy, ShippedAt, Notes, TotalItems, TotalQuantity, DeliveryMethod, TrackingNumber
14. **BookOutLine** — BookOutId, ProductId, RequestedQuantity, PickedQuantity, PackedQuantity, ShippedQuantity, FromLocationId, BatchNumber, Notes
15. **BookOutRfidScan** — BookOutId, BookOutLineId, TagId, ScannedAt, ReaderId, Status
16. **StockTransfer** — TransferNumber (auto-generated: TRF-YYYYMMDD-XXXX), FromWarehouseId, FromZoneId, ToWarehouseId, ToZoneId, Status (Draft/Pending/InTransit/Completed/Cancelled), RequestedBy, ApprovedBy, RequestedAt, ApprovedAt, CompletedAt, Notes, Reason
17. **StockTransferLine** — TransferId, ProductId, RequestedQuantity, TransferredQuantity, FromLocationId, ToLocationId, BatchNumber
18. **StockTransferRfidScan** — TransferId, TransferLineId, TagId, ScanType (Pickup/Delivery), ScannedAt, ReaderId
19. **StockAdjustment** — AdjustmentNumber (auto-generated: ADJ-YYYYMMDD-XXXX), WarehouseId, ZoneId, AdjustmentType (enum: Damage, Expiry, Theft, Found, Correction, WriteOff, Revaluation), Status (Draft/Pending/Approved/Rejected/Completed), RequestedBy, ApprovedBy, Reason, Notes
20. **StockAdjustmentLine** — AdjustmentId, ProductId, LocationId, QuantityBefore, AdjustmentQuantity (positive or negative), QuantityAfter, Reason, BatchNumber
21. **StockCount (Physical Inventory Count)** — CountNumber (auto-generated: CNT-YYYYMMDD-XXXX), WarehouseId, ZoneId, CountType (Full/Cycle/Spot/Blind), Status (Planned/InProgress/Counting/Review/Approved/Completed), ScheduledDate, StartedAt, CompletedAt, CountedBy, ApprovedBy, TotalExpected, TotalCounted, VarianceCount
22. **StockCountLine** — CountId, ProductId, LocationId, SystemQuantity, CountedQuantity, Variance (computed), VariancePercentage (computed), RecountQuantity, IsFlagged, Notes
23. **StockCountRfidScan** — CountId, CountLineId, TagId, ScannedAt, ReaderId, ScanRound (1, 2, 3 for recounts)
24. **PurchaseOrder** — PONumber, SupplierId, WarehouseId, Status (Draft/Submitted/Approved/PartiallyReceived/FullyReceived/Cancelled), OrderDate, ExpectedDeliveryDate, TotalAmount, Currency, Notes, ApprovedBy
25. **PurchaseOrderLine** — PurchaseOrderId, ProductId, OrderedQuantity, UnitPrice, ReceivedQuantity, RemainingQuantity (computed), LineTotal (computed)
26. **Customer** — Code, Name, ContactPerson, Email, Phone, Address, City, Country, CreditLimit, PaymentTerms, IsActive
27. **SalesOrder** — SONumber, CustomerId, WarehouseId, Status, OrderDate, RequiredDate, ShippedDate, TotalAmount
28. **SalesOrderLine** — SalesOrderId, ProductId, OrderedQuantity, UnitPrice, PickedQuantity, ShippedQuantity
29. **Alert** — AlertType (enum: LowStock, Overstock, ExpiringBatch, ReaderOffline, UnauthorizedMovement, AuditVariance), Severity (Info/Warning/Critical), Title, Message, EntityType, EntityId, IsRead, IsResolved, TriggeredAt, ReadAt, ResolvedAt, ResolvedBy
30. **AuditLog** — EntityType, EntityId, Action (Create/Update/Delete/StatusChange), OldValues (JSON), NewValues (JSON), PerformedBy, PerformedAt, IpAddress, UserAgent
31. **User** (ASP.NET Identity extended) — FirstName, LastName, EmployeeId, WarehouseId (default), Department, IsActive, LastLoginAt
32. **NotificationPreference** — UserId, AlertType, EmailEnabled, PushEnabled, InAppEnabled

### Enums (Domain/Enums/)

```csharp
public enum ZoneType { Receiving, Storage, Shipping, Quarantine, Returns, Staging, PickFace }
public enum LocationType { Rack, Bin, Floor, Pallet, Dock }
public enum TagType { Passive, Active, SemiPassive }
public enum TagStatus { Unassigned, Active, Deactivated, Damaged, Lost, Recycled }
public enum ReaderType { FixedPortal, Handheld, Conveyor, DockDoor, Ceiling }
public enum ReaderStatus { Online, Offline, Maintenance, Error }
public enum BookInStatus { Draft, Pending, InProgress, Completed, Cancelled }
public enum BookOutStatus { Draft, Pending, Picking, Packing, ReadyToShip, Shipped, Delivered, Cancelled }
public enum TransferStatus { Draft, Pending, Approved, InTransit, Completed, Cancelled }
public enum AdjustmentType { Damage, Expiry, Theft, Found, Correction, WriteOff, Revaluation }
public enum AdjustmentStatus { Draft, Pending, Approved, Rejected, Completed }
public enum CountType { Full, Cycle, Spot, Blind }
public enum CountStatus { Planned, InProgress, Counting, Review, Approved, Completed }
public enum POStatus { Draft, Submitted, Approved, PartiallyReceived, FullyReceived, Cancelled }
public enum SOStatus { Draft, Confirmed, Picking, Packed, Shipped, Delivered, Cancelled }
public enum AlertSeverity { Info, Warning, Critical }
public enum MovementType { Inbound, Outbound, Transfer, Return, Adjustment, WriteOff }
```

### Value Objects

```csharp
public record EPC(string Value);          // Electronic Product Code — validated format
public record SKU(string Value);          // Stock Keeping Unit
public record DocumentNumber(string Value); // BIN-/BOUT-/TRF-/ADJ-/CNT- prefixed
public record Address(string Line1, string Line2, string City, string State, string PostalCode, string Country);
public record Dimensions(decimal Length, decimal Width, decimal Height, string Unit);
public record Money(decimal Amount, string Currency);
```

---

## DATABASE DESIGN

### EF Core Configuration Rules

1. Use **Fluent API** exclusively — no data annotations on entities
2. One configuration class per entity in `Infrastructure/Persistence/Configurations/`
3. Use `IEntityTypeConfiguration<T>` interface
4. All string columns must have explicit `MaxLength`
5. Use appropriate SQL Server column types (`decimal(18,4)` for money, `nvarchar` for text)
6. Soft delete via global query filters: `.HasQueryFilter(e => !e.IsDeleted)`
7. Indexes on all foreign keys and frequently queried columns
8. Composite unique constraints where needed
9. Computed columns where specified

### DbContext

```csharp
public class RSMSDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
{
    // DbSets for all entities
    // Override SaveChangesAsync to auto-populate audit fields
    // Apply all configurations via: modelBuilder.ApplyConfigurationsFromAssembly(...)
    // Global query filters for soft delete
    // Domain event dispatching after SaveChanges
}
```

### Auto-Generated Document Numbers

Use a database sequence or a dedicated `DocumentSequence` table:
```
BIN-20260410-0001    (Book In)
BOUT-20260410-0001   (Book Out)
TRF-20260410-0001    (Stock Transfer)
ADJ-20260410-0001    (Stock Adjustment)
CNT-20260410-0001    (Stock Count)
PO-20260410-0001     (Purchase Order)
SO-20260410-0001     (Sales Order)
```

Implement via `IDocumentNumberGenerator` service in Application, implemented in Infrastructure.

### Seeding

Seed the following on first migration:
- Default admin user (admin@rsms.com / Admin@123)
- Default roles (Admin, WarehouseManager, Supervisor, Operator, Viewer)
- Sample warehouse with zones and locations
- Product categories
- 50 sample products
- 5 sample suppliers
- 3 sample customers

---

## BACKEND IMPLEMENTATION

### NuGet Packages

```xml
<!-- RSMS.Domain — NO packages (pure .NET) -->

<!-- RSMS.Application -->
MediatR
FluentValidation
FluentValidation.DependencyInjectionExtensions
AutoMapper
AutoMapper.Extensions.Microsoft.DependencyInjection
Microsoft.Extensions.Logging.Abstractions

<!-- RSMS.Infrastructure -->
Microsoft.EntityFrameworkCore.SqlServer
Microsoft.EntityFrameworkCore.Tools
Microsoft.AspNetCore.Identity.EntityFrameworkCore
Microsoft.AspNetCore.SignalR
Serilog.Extensions.Logging
Serilog.Sinks.MSSqlServer
Serilog.Sinks.Console

<!-- RSMS.API -->
Swashbuckle.AspNetCore
Microsoft.AspNetCore.Authentication.JwtBearer
Serilog.AspNetCore
AspNetCoreRateLimit
Microsoft.AspNetCore.Mvc.Versioning
```

### API Controller Pattern

```csharp
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    [HttpGet]
    [ProducesResponseType(typeof(PaginatedList<ProductDto>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] GetProductsQuery query)
        => Ok(await _mediator.Send(query));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
        => Ok(await _mediator.Send(new GetProductByIdQuery(id)));

    [HttpPost]
    [Authorize(Roles = "Admin,WarehouseManager")]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
        => CreatedAtAction(nameof(GetById), new { id = await _mediator.Send(command) }, null);

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductCommand command)
    {
        command.Id = id;
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _mediator.Send(new DeleteProductCommand(id));
        return NoContent();
    }
}
```

### API Endpoints Required

```
# Authentication
POST   /api/v1/auth/login
POST   /api/v1/auth/register
POST   /api/v1/auth/refresh-token
POST   /api/v1/auth/revoke-token
GET    /api/v1/auth/me
PUT    /api/v1/auth/change-password

# Dashboard
GET    /api/v1/dashboard/summary
GET    /api/v1/dashboard/stock-levels
GET    /api/v1/dashboard/recent-movements
GET    /api/v1/dashboard/alerts
GET    /api/v1/dashboard/warehouse-utilization
GET    /api/v1/dashboard/book-in-out-trend

# Products
GET    /api/v1/products
GET    /api/v1/products/{id}
POST   /api/v1/products
PUT    /api/v1/products/{id}
DELETE /api/v1/products/{id}
GET    /api/v1/products/search?term=
GET    /api/v1/products/{id}/stock-levels
GET    /api/v1/products/{id}/movement-history
GET    /api/v1/products/categories

# Suppliers
CRUD   /api/v1/suppliers

# Customers
CRUD   /api/v1/customers

# Warehouses
CRUD   /api/v1/warehouses
GET    /api/v1/warehouses/{id}/zones
GET    /api/v1/warehouses/{id}/inventory-summary
CRUD   /api/v1/warehouses/{warehouseId}/zones
CRUD   /api/v1/warehouses/{warehouseId}/zones/{zoneId}/locations

# RFID Management
CRUD   /api/v1/rfid/tags
POST   /api/v1/rfid/tags/assign            # Assign tag to product
POST   /api/v1/rfid/tags/deactivate
POST   /api/v1/rfid/tags/bulk-register
GET    /api/v1/rfid/tags/{epc}/locate       # Last known location
CRUD   /api/v1/rfid/readers
GET    /api/v1/rfid/readers/{id}/status
POST   /api/v1/rfid/readers/{id}/ping
GET    /api/v1/rfid/reads                   # Raw reads (paginated)
POST   /api/v1/rfid/reads/ingest            # Bulk ingest from reader

# Book In (Goods Receipt)
GET    /api/v1/book-in
GET    /api/v1/book-in/{id}
POST   /api/v1/book-in                      # Create draft
PUT    /api/v1/book-in/{id}
POST   /api/v1/book-in/{id}/start           # Begin receiving
POST   /api/v1/book-in/{id}/scan            # Register RFID scan
POST   /api/v1/book-in/{id}/complete        # Complete receiving
POST   /api/v1/book-in/{id}/cancel
GET    /api/v1/book-in/{id}/scans           # View scanned tags

# Book Out (Goods Issue)
GET    /api/v1/book-out
GET    /api/v1/book-out/{id}
POST   /api/v1/book-out
PUT    /api/v1/book-out/{id}
POST   /api/v1/book-out/{id}/start-picking
POST   /api/v1/book-out/{id}/scan           # RFID pick verification
POST   /api/v1/book-out/{id}/pack
POST   /api/v1/book-out/{id}/ship
POST   /api/v1/book-out/{id}/cancel
GET    /api/v1/book-out/{id}/scans

# Stock Transfer
GET    /api/v1/stock-transfers
GET    /api/v1/stock-transfers/{id}
POST   /api/v1/stock-transfers
PUT    /api/v1/stock-transfers/{id}
POST   /api/v1/stock-transfers/{id}/approve
POST   /api/v1/stock-transfers/{id}/start
POST   /api/v1/stock-transfers/{id}/scan    # RFID scan at pickup/delivery
POST   /api/v1/stock-transfers/{id}/complete
POST   /api/v1/stock-transfers/{id}/cancel
GET    /api/v1/stock-transfers/{id}/scans

# Stock Adjustment
GET    /api/v1/stock-adjustments
GET    /api/v1/stock-adjustments/{id}
POST   /api/v1/stock-adjustments
PUT    /api/v1/stock-adjustments/{id}
POST   /api/v1/stock-adjustments/{id}/submit
POST   /api/v1/stock-adjustments/{id}/approve
POST   /api/v1/stock-adjustments/{id}/reject
POST   /api/v1/stock-adjustments/{id}/complete

# Stock Count
GET    /api/v1/stock-counts
GET    /api/v1/stock-counts/{id}
POST   /api/v1/stock-counts
POST   /api/v1/stock-counts/{id}/start
POST   /api/v1/stock-counts/{id}/scan       # RFID scan during count
POST   /api/v1/stock-counts/{id}/submit      # Submit for review
POST   /api/v1/stock-counts/{id}/approve
POST   /api/v1/stock-counts/{id}/complete
GET    /api/v1/stock-counts/{id}/variances

# Purchase Orders
CRUD   /api/v1/purchase-orders
POST   /api/v1/purchase-orders/{id}/approve
POST   /api/v1/purchase-orders/{id}/cancel
GET    /api/v1/purchase-orders/{id}/receiving-status

# Sales Orders
CRUD   /api/v1/sales-orders
POST   /api/v1/sales-orders/{id}/confirm
POST   /api/v1/sales-orders/{id}/cancel

# Inventory
GET    /api/v1/inventory                     # Current stock with filters
GET    /api/v1/inventory/by-warehouse/{warehouseId}
GET    /api/v1/inventory/by-product/{productId}
GET    /api/v1/inventory/low-stock
GET    /api/v1/inventory/movements            # Stock movement history
GET    /api/v1/inventory/valuation             # Stock valuation report
GET    /api/v1/inventory/aging                 # Stock aging report

# Alerts & Notifications
GET    /api/v1/alerts
GET    /api/v1/alerts/unread-count
PUT    /api/v1/alerts/{id}/read
PUT    /api/v1/alerts/{id}/resolve
PUT    /api/v1/alerts/mark-all-read

# Reports
GET    /api/v1/reports/stock-summary
GET    /api/v1/reports/movement-report
GET    /api/v1/reports/book-in-report
GET    /api/v1/reports/book-out-report
GET    /api/v1/reports/transfer-report
GET    /api/v1/reports/adjustment-report
GET    /api/v1/reports/count-variance-report
GET    /api/v1/reports/supplier-performance
GET    /api/v1/reports/product-velocity
GET    /api/v1/reports/warehouse-utilization
POST   /api/v1/reports/export/{reportType}    # Export to Excel/PDF

# Audit Log
GET    /api/v1/audit-logs

# Settings / Admin
GET    /api/v1/admin/users
PUT    /api/v1/admin/users/{id}
GET    /api/v1/admin/roles
POST   /api/v1/admin/roles
GET    /api/v1/admin/system-settings
PUT    /api/v1/admin/system-settings
```

### SignalR Hubs

```csharp
public class RfidHub : Hub
{
    // Methods:
    // SendTagRead(TagReadDto read)           — real-time tag scan events
    // SendBookInProgress(BookInProgressDto)  — live receiving progress
    // SendBookOutProgress(BookOutProgressDto)
    // SendTransferProgress(TransferProgressDto)
    // SendCountProgress(CountProgressDto)
    // SendAlert(AlertDto alert)              — push alert notifications
    // SendDashboardUpdate(DashboardDto)      — live dashboard refresh
    // SendReaderStatus(ReaderStatusDto)      — reader online/offline
}
```

### Middleware Stack (ordered)

1. ExceptionHandlingMiddleware (global try-catch, ProblemDetails response)
2. CorrelationIdMiddleware (X-Correlation-Id header)
3. RequestLoggingMiddleware (Serilog structured logging)
4. PerformanceMiddleware (log slow requests > 500ms)
5. Authentication/Authorization
6. RateLimiting
7. API Versioning

### Result Pattern

All application layer handlers return a `Result<T>` or `Result`:

```csharp
public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Data { get; }
    public string? ErrorMessage { get; }
    public List<string> Errors { get; }
    public int StatusCode { get; }

    public static Result<T> Success(T data) => ...;
    public static Result<T> Failure(string error, int statusCode = 400) => ...;
    public static Result<T> NotFound(string message) => ...;
}
```

---

## FRONTEND IMPLEMENTATION

### Angular Configuration

- Use **standalone components** (Angular 18 style, no NgModules for features)
- Use **Angular signals** where beneficial
- Use **Reactive Forms** for all forms
- Use **Angular Material** as the component library
- Use **Tailwind CSS** for utility styling alongside Material
- Use **lazy loading** for all feature routes
- State management: **NgRx ComponentStore** per feature (NOT global NgRx store — keep it simple)

### UI Layout

```
┌──────────────────────────────────────────────────────┐
│  HEADER: Logo | Breadcrumb | Search | Alerts | User  │
├──────────┬───────────────────────────────────────────┤
│          │                                           │
│ SIDEBAR  │              MAIN CONTENT                 │
│          │                                           │
│ Dashboard│         (Router Outlet)                   │
│ Inventory│                                           │
│ Book In  │                                           │
│ Book Out │                                           │
│ Transfers│                                           │
│ Adjustmt │                                           │
│ Stk Count│                                           │
│ Products │                                           │
│ Suppliers│                                           │
│ Customers│                                           │
│ PO       │                                           │
│ SO       │                                           │
│ RFID Mgmt│                                           │
│ Reports  │                                           │
│ Alerts   │                                           │
│ Audit Log│                                           │
│ Settings │                                           │
│          │                                           │
├──────────┴───────────────────────────────────────────┤
│  FOOTER: © 2026 RSMS | Version                      │
└──────────────────────────────────────────────────────┘
```

### Color Theme

```scss
$primary: #1E3A5F;       // Deep navy blue — professional, enterprise
$accent: #00A896;        // Teal green — freshness, stock health
$warn: #E63946;          // Red — alerts, critical
$success: #2DC653;       // Green — completed, healthy
$warning: #F4A261;       // Amber — pending, low stock
$info: #457B9D;          // Steel blue — informational
$bg-light: #F8F9FA;      // Light gray background
$bg-card: #FFFFFF;
$text-primary: #212529;
$text-secondary: #6C757D;
```

### Shared Data Table Component

Every list view must use a reusable `<app-data-table>` component that supports:
- Server-side pagination (PageIndex, PageSize)
- Server-side sorting (SortColumn, SortDirection)
- Column-level filtering
- Global search
- Row selection (single/multi)
- Action buttons per row
- Export to Excel/CSV
- Column visibility toggle
- Loading skeleton
- Empty state illustration

### Feature Module Pattern

Each feature module follows this structure:
```
features/book-in/
├── components/
│   ├── book-in-list/
│   │   ├── book-in-list.component.ts
│   │   ├── book-in-list.component.html
│   │   └── book-in-list.component.scss
│   ├── book-in-form/
│   │   ├── book-in-form.component.ts
│   │   ├── book-in-form.component.html
│   │   └── book-in-form.component.scss
│   ├── book-in-detail/
│   ├── book-in-rfid-scan/              # Live RFID scanning panel
│   └── book-in-summary/
├── services/
│   └── book-in.service.ts               # HTTP calls
├── store/
│   └── book-in.store.ts                 # ComponentStore
├── models/
│   ├── book-in.model.ts
│   └── book-in-line.model.ts
├── book-in.routes.ts
└── index.ts
```

---

## MODULE SPECIFICATIONS

### 1. DASHBOARD MODULE

**Purpose**: Real-time operational overview of the entire warehouse system.

**Components**:
- `DashboardComponent` (container)
- `KpiCardsComponent` — 6 KPI cards in a row:
  - Total Products (count)
  - Total Stock Value (currency)
  - Items In Today (Book In quantity today)
  - Items Out Today (Book Out quantity today)
  - Active Transfers (in-transit count)
  - Critical Alerts (unread count, red badge)
- `StockLevelChartComponent` — Bar chart showing top 10 products by quantity
- `MovementTrendComponent` — Line chart showing Book In vs Book Out over last 30 days
- `WarehouseUtilizationComponent` — Donut chart per warehouse showing capacity %
- `LowStockAlertTableComponent` — Table of products below reorder level
- `RecentActivityFeedComponent` — Timeline showing last 20 stock movements
- `ReaderStatusPanelComponent` — Grid of RFID readers showing online/offline status (live via SignalR)
- `PendingApprovalsComponent` — List of items needing approval (transfers, adjustments)

**Real-time**: All cards and charts refresh via SignalR `DashboardUpdate` events.

### 2. BOOK IN MODULE (Goods Receipt / Inward)

**Purpose**: Receive goods into the warehouse with RFID verification.

**Workflow**:
1. Create Book In (manually or from Purchase Order)
2. Add line items (products, expected quantities)
3. Start Receiving → Status changes to InProgress
4. RFID Scanning Phase:
   - Operator scans items at receiving dock
   - Each RFID scan matches against expected items
   - Real-time progress bar shows received vs expected
   - Mismatches highlighted (unexpected product, duplicate scan)
   - Damaged/rejected items can be flagged per line
5. Complete Receiving → Stock added to inventory
6. Print receipt / receiving report

**UI Pages**:
- Book In List — filterable by status, date range, warehouse, supplier, PO number
- Book In Create/Edit — form with header + line items (add/remove lines dynamically)
- Book In Detail — read-only view with all info, scan history, status timeline
- Book In RFID Scan — dedicated scanning screen:
  ```
  ┌─────────────────────────────────────────────────┐
  │  BOOK IN: BIN-20260410-0001     Status: IN PROGRESS │
  │  Supplier: ABC Corp | PO: PO-20260408-0012     │
  ├─────────────────────────────────────────────────┤
  │  SCAN PROGRESS ██████████░░░░░░  67% (40/60)   │
  ├────────────────────────┬────────────────────────┤
  │  EXPECTED ITEMS        │  LIVE SCAN FEED        │
  │  ┌──────────────────┐  │  ✅ 14:32:01 Widget-A  │
  │  │ Widget-A   20/30 │  │  ✅ 14:32:00 Widget-A  │
  │  │ Widget-B   15/20 │  │  ✅ 14:31:58 Gadget-B  │
  │  │ Gadget-C    5/10 │  │  ⚠️ 14:31:55 UNKNOWN   │
  │  └──────────────────┘  │  ✅ 14:31:52 Widget-A  │
  ├────────────────────────┴────────────────────────┤
  │  [Complete Receiving]  [Flag Damaged]  [Cancel]  │
  └─────────────────────────────────────────────────┘
  ```

### 3. BOOK OUT MODULE (Goods Issue / Dispatch)

**Purpose**: Pick, pack, and ship goods out with RFID verification.

**Workflow**:
1. Create Book Out (manually or from Sales Order)
2. Add line items with requested quantities
3. Start Picking → generates pick list, Status: Picking
4. RFID-verified picking:
   - Operator scans items from pick locations
   - System validates correct product and quantity
   - Warns if wrong product picked
5. Packing → Status: Packing
6. Ship → Enter tracking details, Status: Shipped
7. Stock deducted from inventory

**UI Pages**: Same pattern as Book In — List, Create/Edit, Detail, RFID Scan

### 4. STOCK TRANSFER MODULE

**Purpose**: Move stock between warehouses or zones within a warehouse.

**Workflow**:
1. Create Transfer Request (from warehouse/zone → to warehouse/zone)
2. Submit for Approval (if cross-warehouse or above threshold)
3. Approve / Reject
4. Start Transfer → Status: InTransit
5. RFID Scan at Pickup point (verify items leaving)
6. RFID Scan at Delivery point (verify items arriving)
7. Complete → Inventory updated at both ends

**UI Pages**: List, Create/Edit, Detail, Approval Queue, RFID Scan (dual-panel for pickup and delivery)

### 5. STOCK ADJUSTMENT MODULE

**Purpose**: Adjust stock for damages, expiry, theft, corrections.

**Workflow**:
1. Create Adjustment (select type: Damage, Expiry, Theft, Found, Correction, WriteOff)
2. Add line items (product, location, adjustment quantity +/-)
3. Submit for approval
4. Manager approves/rejects
5. On approval → inventory updated, audit log entry created
6. Negative adjustments generate alerts

**UI Pages**: List, Create/Edit, Detail, Approval Queue

### 6. STOCK COUNT MODULE (Physical Inventory)

**Purpose**: Periodic cycle counts using RFID for fast counting.

**Workflow**:
1. Schedule Count (select warehouse, zone, count type)
2. Start Count → System records expected quantities
3. RFID Count Phase:
   - Operator walks through zone with handheld reader
   - System captures all tags in the zone
   - Real-time comparison: counted vs system quantity
4. Submit Count → Variances calculated
5. Review Variances — manager reviews large variances
6. Recount flagged items if needed
7. Approve → Adjustments auto-created for variances

**UI Pages**: List, Create, Count Scanning Screen, Variance Review, Detail

### 7. INVENTORY MODULE

**Purpose**: View current stock levels across all warehouses.

**UI Pages**:
- Stock Overview — master grid with all products across all warehouses
- Stock by Warehouse — warehouse selector, then stock in that warehouse by zone/location
- Stock by Product — product selector, then stock of that product in all warehouses
- Movement History — chronological log of all stock movements with filters
- Low Stock Report — products below reorder level
- Stock Valuation — total value of stock by warehouse, category, product

### 8. PURCHASE ORDERS MODULE

**Workflow**: Create PO → Submit → Approve → Supplier delivers → Book In created from PO → Mark as Received (partial or full).

### 9. RFID MANAGEMENT MODULE

**Purpose**: Manage RFID tags and reader devices.

**UI Pages**:
- Tag Registry — list all tags, filter by status, assign/deactivate
- Tag Assignment — assign unregistered tags to products (bulk import CSV)
- Reader Management — list readers, view status, configure
- Reader Health Dashboard — real-time grid showing all readers with uptime, last heartbeat, signal quality
- Raw Read Log — searchable log of tag reads (for debugging)
- Tag Locate — enter EPC, see last known location on a warehouse map

### 10. PRODUCTS MODULE

Standard CRUD with: category tree, bulk import/export, image upload, stock levels tab, movement history tab.

### 11. SUPPLIERS MODULE

Standard CRUD with: performance metrics (on-time delivery %, quality %), order history tab.

### 12. REPORTS MODULE

**Reports Available**:
- Stock Summary Report (by warehouse, by category, by product)
- Stock Movement Report (date range, movement type filters)
- Book In Report (by date, supplier, warehouse)
- Book Out Report (by date, customer, warehouse)
- Transfer Report
- Adjustment Report
- Stock Count Variance Report
- Supplier Performance Report
- Product Velocity Report (fast/slow moving analysis)
- Warehouse Utilization Report
- Stock Aging Report (how long items have been in stock)

Each report: filterable, exportable to Excel and PDF, printable.

### 13. ALERTS MODULE

Alert types auto-generated by background services:
- Low Stock (quantity ≤ reorder level)
- Overstock (quantity > max level)
- Expiring Batch (within 30 days of expiry)
- Reader Offline (no heartbeat in 5 minutes)
- Unauthorized Movement (tag read in unexpected zone)
- Count Variance (variance > 5%)

**UI**: Notification bell with badge count, dropdown panel, full alerts page with filters and resolution workflow.

### 14. AUDIT LOG MODULE

Complete trail of all changes. Read-only. Filterable by entity type, action, user, date range.

### 15. SETTINGS / ADMIN MODULE

- User Management (list, create, edit, role assignment, activate/deactivate)
- Role Management (list roles, assign permissions)
- System Settings (company info, default warehouse, document number prefixes, alert thresholds)
- Warehouse-level settings (default zones, auto-assignment rules)

---

## CODING STANDARDS

### C# Backend

- Use C# 12 features: primary constructors, collection expressions, pattern matching
- `readonly record struct` for DTOs where appropriate
- `sealed` keyword on classes not designed for inheritance
- Async/await everywhere — never `.Result` or `.Wait()`
- Use `CancellationToken` in all async methods
- No business logic in controllers — maximum 3 lines per action method
- Private fields: `_camelCase`
- Interfaces: `IServiceName`
- Constants: `PascalCase` in static classes
- Use `nameof()` instead of magic strings
- Guard clauses at method entry (use `ArgumentNullException.ThrowIfNull`)
- Nullable reference types enabled (`<Nullable>enable</Nullable>`)

### Angular / TypeScript Frontend

- Strict TypeScript (`strict: true` in tsconfig)
- Use `type` or `interface` for all models — never `any`
- Use `inject()` function instead of constructor injection
- Observables with `async` pipe in templates — avoid manual subscriptions
- Use `DestroyRef` and `takeUntilDestroyed()` for subscription cleanup
- OnPush change detection on all components
- Trackby function on all `*ngFor` / `@for` loops
- Reactive forms with typed `FormGroup<T>`
- File naming: `kebab-case.component.ts`
- Each component in its own folder with co-located HTML, SCSS, spec
- Constants in UPPER_SNAKE_CASE
- Services must return `Observable<T>` — components subscribe or use async pipe

### API Response Envelope

```json
{
  "success": true,
  "data": { ... },
  "message": "Products retrieved successfully",
  "errors": [],
  "meta": {
    "currentPage": 1,
    "pageSize": 20,
    "totalCount": 150,
    "totalPages": 8
  }
}
```

---

## ERROR HANDLING & LOGGING

### Backend Errors

- Global `ExceptionHandlingMiddleware` catches all unhandled exceptions
- Return RFC 7807 `ProblemDetails` for all errors
- Log with Serilog structured logging
- Correlation ID passed through all layers
- Custom exception types: `NotFoundException`, `ValidationException`, `BusinessRuleException`, `ConflictException`, `ForbiddenException`

### Frontend Errors

- Global `ErrorInterceptor` catches HTTP errors
- Show toast notifications for user-facing errors
- Redirect to login on 401
- Show "forbidden" page on 403
- Log errors to console in dev, to server endpoint in prod

### Logging Levels

- **Error**: Unhandled exceptions, database failures, external service failures
- **Warning**: Business rule violations, validation failures, slow queries
- **Information**: Request/response logs, status changes, key operations
- **Debug**: Detailed flow, variable values (dev only)

---

## SECURITY

- JWT tokens with 60-min expiry + refresh tokens (7 days, stored in DB)
- Role-based authorization (Admin, WarehouseManager, Supervisor, Operator, Viewer)
- CORS configured for Angular dev server and production domain
- Rate limiting on auth endpoints (5 attempts per minute)
- Input validation on all endpoints (FluentValidation)
- SQL injection prevention via EF Core parameterized queries
- XSS prevention via Angular's built-in sanitization
- HTTPS enforced
- Anti-forgery tokens for state-changing operations
- Password policy: minimum 8 chars, uppercase, lowercase, digit, special char
- Account lockout after 5 failed attempts

### Role Permissions Matrix

| Feature | Admin | WarehouseManager | Supervisor | Operator | Viewer |
|---|---|---|---|---|---|
| Dashboard | Full | Full | Full | Limited | View |
| Products | CRUD | CRUD | View | View | View |
| Book In | Full | Full | Create/Edit | Scan Only | View |
| Book Out | Full | Full | Create/Edit | Scan Only | View |
| Transfers | Full | Full + Approve | Create | Scan Only | View |
| Adjustments | Full + Approve | Approve | Create | - | View |
| Stock Count | Full | Full + Approve | Create/Count | Count Only | View |
| Reports | Full | Full | Full | Limited | View |
| RFID Mgmt | Full | Full | View | View | - |
| Alerts | Full | Full | View | View | View |
| Users/Roles | Full | View | - | - | - |
| Settings | Full | Limited | - | - | - |
| Audit Log | Full | View | View | - | - |

---

## TESTING STRATEGY

### Backend Tests

- **Domain.Tests**: Entity behavior, value object validation, domain service logic
- **Application.Tests**: Handler tests with mocked repositories (use Moq/NSubstitute)
- **Infrastructure.Tests**: Repository tests with in-memory EF Core database
- **API.Tests**: Integration tests with `WebApplicationFactory<Program>`, test database

### Frontend Tests

- **Unit Tests** (Karma + Jasmine): Services, stores, pipes, utility functions
- **Component Tests**: Shallow rendering with mocked services
- **E2E Tests** (Cypress): Critical workflows — login, book in, book out, transfer

### Test Naming Convention

```csharp
[Fact]
public async Task Handle_ValidCommand_ShouldCreateProductAndReturnId()

[Fact]
public async Task Handle_DuplicateSku_ShouldThrowConflictException()
```

---

## DEVOPS & DEPLOYMENT

### Docker

```yaml
# docker-compose.yml provides:
- rsms-api (ASP.NET Core)
- rsms-web (Angular served via nginx)
- rsms-db (SQL Server 2022)
- rsms-seq (Seq for structured log viewing — optional)
```

### Database Migrations

- Use EF Core Code-First migrations
- Migration commands:
  ```bash
  dotnet ef migrations add MigrationName -p src/Infrastructure/RSMS.Infrastructure -s src/Presentation/RSMS.API
  dotnet ef database update -p src/Infrastructure/RSMS.Infrastructure -s src/Presentation/RSMS.API
  ```
- Never edit generated migration files manually
- Seed data in a separate `DataSeeder` class called from `Program.cs`

### Environment Configuration

- `appsettings.json` — shared settings
- `appsettings.Development.json` — local dev settings
- `appsettings.Production.json` — prod settings (connection strings via env vars / Azure Key Vault)
- Angular: `environment.ts` / `environment.prod.ts`

---

## IMPLEMENTATION ORDER

When building this system, follow this order to ensure dependencies are satisfied:

### Phase 1 — Foundation
1. Create solution structure and all projects
2. Set up Domain layer (base entities, enums, value objects)
3. Set up Infrastructure layer (DbContext, configurations, migrations)
4. Set up API layer (Program.cs, middleware, Swagger)
5. Set up Angular project with layout shell (sidebar, header, routing)
6. Implement Authentication (Identity, JWT, login page)
7. Seed database with sample data

### Phase 2 — Core Master Data
8. Products module (full CRUD, both backend + frontend)
9. Suppliers module
10. Customers module
11. Warehouses, Zones, Locations module
12. Shared data table component

### Phase 3 — RFID Foundation
13. RFID Tags module (register, assign, deactivate)
14. RFID Readers module (CRUD, status monitoring)
15. Tag Reads ingestion endpoint
16. SignalR hub setup

### Phase 4 — Core Operations
17. Book In module (full workflow with RFID scanning)
18. Book Out module (full workflow with RFID scanning)
19. Stock Transfer module (full workflow)
20. Inventory module (stock views)

### Phase 5 — Stock Control
21. Stock Adjustment module
22. Stock Count module
23. Purchase Orders module
24. Sales Orders module

### Phase 6 — Intelligence & Monitoring
25. Dashboard module (KPIs, charts, real-time updates)
26. Alerts module (auto-generation, notification)
27. Reports module (all report types with export)
28. Audit Log module

### Phase 7 — Polish
29. Settings / Admin module
30. Role-based access enforcement throughout
31. Error handling review
32. Performance optimization (indexes, eager loading review)
33. Documentation

---

## IMPORTANT NOTES FOR CLAUDE CODE

1. **Always create complete, working files** — no placeholder comments like `// TODO` or `// implement later`. Every file must be fully functional.
2. **Follow the dependency rule strictly** — Domain has zero external dependencies. Application references only Domain. Infrastructure references Application. API references Application (not Infrastructure directly for business logic).
3. **Use consistent naming across the full stack** — e.g., if the entity is `BookIn`, the controller is `BookInController`, the service is `book-in.service.ts`, the route is `/book-in`, and the component folder is `book-in`.
4. **Every entity must have a Fluent API configuration** — no data annotations on domain entities.
5. **Every form must have validation** — both client-side (Angular reactive form validators) and server-side (FluentValidation).
6. **Every list page must use the shared DataTable component** with server-side pagination.
7. **The RFID scanning screens are the most critical UI** — they must feel real-time, responsive, and visually clear. Use Angular Material cards, progress bars, and color-coded status indicators.
8. **Document number generation must be atomic** — use database sequences or row-level locking to prevent duplicates under concurrent access.
9. **All status transitions must be validated** — e.g., a Book In cannot go from Draft to Completed; it must go Draft → InProgress → Completed. Implement a state machine pattern for each workflow entity.
10. **Soft delete everything** — never physically delete records. All queries must respect the global query filter.
11. **Audit trail is mandatory** — every create, update, delete, and status change must be logged to the AuditLog table automatically via EF Core interceptors or SaveChanges override.
12. **Use pagination everywhere** — never return unbounded result sets. Default page size: 20, max: 100.
13. **Return proper HTTP status codes**: 200 OK, 201 Created, 204 NoContent, 400 Bad Request, 401 Unauthorized, 403 Forbidden, 404 Not Found, 409 Conflict, 422 Unprocessable Entity, 500 Internal Server Error.
14. **All monetary values use DECIMAL(18,4)** in the database and `decimal` in C#.
15. **All date/time values stored in UTC** — converted to local time only in the Angular frontend.
