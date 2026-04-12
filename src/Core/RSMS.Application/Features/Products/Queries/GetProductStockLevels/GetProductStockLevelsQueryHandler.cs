using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Application.Features.Products.Queries.GetProducts;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Products.Queries.GetProductStockLevels;

public sealed class GetProductStockLevelsQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetProductStockLevelsQuery, IReadOnlyList<ProductStockLevelDto>>
{
    public async Task<IReadOnlyList<ProductStockLevelDto>> Handle(
        GetProductStockLevelsQuery request,
        CancellationToken cancellationToken)
    {
        var exists = await unitOfWork.Products.ExistsAsync(
            p => p.Id == request.ProductId, cancellationToken);
        if (!exists)
            throw new NotFoundException(nameof(Domain.Entities.Product), request.ProductId);

        var inventoryRecords = await unitOfWork.Inventory.GetByProductAsync(
            request.ProductId, cancellationToken);

        return inventoryRecords.Select(i => new ProductStockLevelDto
        {
            WarehouseId = i.WarehouseId,
            WarehouseName = i.Warehouse?.Name ?? string.Empty,
            ZoneName = i.Zone?.ZoneCode,
            LocationCode = i.Location?.LocationCode,
            QuantityOnHand = i.QuantityOnHand,
            QuantityReserved = i.QuantityReserved,
            QuantityAvailable = i.QuantityAvailable,
            LastCountedAt = i.LastCountedAt,
        }).ToList();
    }
}
