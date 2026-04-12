namespace RSMS.Application.Features.Warehouses.Queries.GetWarehouses;

public sealed record WarehouseDto
{
    public int Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? Country { get; init; }
    public int Capacity { get; init; }
    public string? ManagerName { get; init; }
    public string? ContactPhone { get; init; }
    public bool IsActive { get; init; }
    public int ZoneCount { get; init; }
    public DateTime CreatedAt { get; init; }
}
