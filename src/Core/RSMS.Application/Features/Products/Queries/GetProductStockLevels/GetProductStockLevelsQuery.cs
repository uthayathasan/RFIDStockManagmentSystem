using MediatR;
using RSMS.Application.Features.Products.Queries.GetProducts;

namespace RSMS.Application.Features.Products.Queries.GetProductStockLevels;

public sealed record GetProductStockLevelsQuery(int ProductId) : IRequest<IReadOnlyList<ProductStockLevelDto>>;
