using MediatR;
using RSMS.Application.Features.Products.Queries.GetProducts;

namespace RSMS.Application.Features.Products.Queries.SearchProducts;

public sealed record SearchProductsQuery(string Term) : IRequest<IReadOnlyList<ProductDto>>;
