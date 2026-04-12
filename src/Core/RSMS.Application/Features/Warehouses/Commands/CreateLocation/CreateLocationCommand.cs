using MediatR;
using RSMS.Domain.Enums;

namespace RSMS.Application.Features.Warehouses.Commands.CreateLocation;

public sealed record CreateLocationCommand : IRequest<int>
{
    public int WarehouseId { get; init; }
    public int ZoneId { get; init; }
    public string LocationCode { get; init; } = string.Empty;
    public LocationType LocationType { get; init; }
    public int MaxCapacity { get; init; }
}
