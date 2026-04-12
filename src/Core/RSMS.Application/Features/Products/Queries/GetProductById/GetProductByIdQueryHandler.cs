using AutoMapper;
using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Application.Features.Products.Queries.GetProducts;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Products.Queries.GetProductById;

public sealed class GetProductByIdQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    public async Task<ProductDto> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        var product = await unitOfWork.Products.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Product), request.Id);

        return mapper.Map<ProductDto>(product);
    }
}
