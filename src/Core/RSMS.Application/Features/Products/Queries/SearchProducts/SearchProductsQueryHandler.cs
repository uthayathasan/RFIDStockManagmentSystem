using AutoMapper;
using MediatR;
using RSMS.Application.Features.Products.Queries.GetProducts;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Products.Queries.SearchProducts;

public sealed class SearchProductsQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SearchProductsQuery, IReadOnlyList<ProductDto>>
{
    public async Task<IReadOnlyList<ProductDto>> Handle(
        SearchProductsQuery request,
        CancellationToken cancellationToken)
    {
        var products = await unitOfWork.Products.SearchAsync(request.Term, cancellationToken);
        return mapper.Map<List<ProductDto>>(products);
    }
}
