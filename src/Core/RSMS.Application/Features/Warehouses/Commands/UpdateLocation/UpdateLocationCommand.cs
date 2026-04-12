using MediatR;
using RSMS.Domain.Enums;

namespace RSMS.Application.Features.Warehouses.Commands.UpdateLocation;

public sealed class UpdateLocationCommand : IRequest
{
    public int Id { get; set; }
    public int WarehouseId { get; set; }
    public int ZoneId { get; set; }
    public string LocationCode { get; init; } = string.Empty;
    public LocationType LocationType { get; init; }
    public int MaxCapacity { get; init; }
    public bool IsActive { get; init; } = true;
}
