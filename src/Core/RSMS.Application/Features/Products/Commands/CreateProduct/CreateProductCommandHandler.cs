using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Products.Commands.CreateProduct;

public sealed class CreateProductCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<CreateProductCommand, int>
{
    public async Task<int> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var skuNormalized = request.SKU.Trim().ToUpperInvariant();

        if (await unitOfWork.Products.SkuExistsAsync(skuNormalized, null, cancellationToken))
            throw new ConflictException($"A product with SKU '{skuNormalized}' already exists.");

        if (request.CategoryId.HasValue)
        {
            var categoryExists = await unitOfWork.ProductCategories
                .ExistsAsync(c => c.Id == request.CategoryId.Value, cancellationToken);
            if (!categoryExists)
                throw new NotFoundException(nameof(ProductCategory), request.CategoryId.Value);
        }

        var product = new Product(
            skuNormalized,
            request.Name,
            request.UnitPrice,
            request.CostPrice,
            request.ReorderLevel,
            request.ReorderQuantity);

        product.Update(
            request.Name,
            request.Description,
            request.CategoryId,
            request.SubCategory,
            request.Brand,
            request.UnitOfMeasure,
            request.UnitPrice,
            request.CostPrice,
            request.Weight,
            request.ReorderLevel,
            request.ReorderQuantity,
            request.LeadTimeDays,
            request.ImageUrl,
            request.Barcode);

        if (request.DimensionLength.HasValue &&
            request.DimensionWidth.HasValue &&
            request.DimensionHeight.HasValue &&
            !string.IsNullOrWhiteSpace(request.DimensionUnit))
        {
            product.SetDimensions(
                request.DimensionLength.Value,
                request.DimensionWidth.Value,
                request.DimensionHeight.Value,
                request.DimensionUnit);
        }

        await unitOfWork.Products.AddAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}
