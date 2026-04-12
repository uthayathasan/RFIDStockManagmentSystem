using MediatR;
using RSMS.Application.Features.Products.Queries.GetProducts;

namespace RSMS.Application.Features.Products.Queries.GetProductById;

public sealed record GetProductByIdQuery(int Id) : IRequest<ProductDto>;
