using MediatR;

namespace RSMS.Application.Features.Warehouses.Commands.CreateWarehouse;

public sealed record CreateWarehouseCommand : IRequest<int>
{
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? Country { get; init; }
    public int Capacity { get; init; }
    public string? ManagerName { get; init; }
    public string? ContactPhone { get; init; }
}
