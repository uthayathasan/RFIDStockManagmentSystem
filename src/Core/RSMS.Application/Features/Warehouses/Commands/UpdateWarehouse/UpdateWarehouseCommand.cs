using MediatR;

namespace RSMS.Application.Features.Warehouses.Commands.UpdateWarehouse;

public sealed class UpdateWarehouseCommand : IRequest
{
    public int Id { get; set; }
    public string Name { get; init; } = string.Empty;
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? Country { get; init; }
    public int Capacity { get; init; }
    public string? ManagerName { get; init; }
    public string? ContactPhone { get; init; }
    public bool IsActive { get; init; } = true;
}
