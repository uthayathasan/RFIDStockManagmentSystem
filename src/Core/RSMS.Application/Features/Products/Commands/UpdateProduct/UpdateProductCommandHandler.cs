using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.Products.Commands.UpdateProduct;

public sealed class UpdateProductCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateProductCommand>
{
    public async Task Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await unitOfWork.Products.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        if (request.CategoryId.HasValue)
        {
            var categoryExists = await unitOfWork.ProductCategories
                .ExistsAsync(c => c.Id == request.CategoryId.Value, cancellationToken);
            if (!categoryExists)
                throw new NotFoundException(nameof(ProductCategory), request.CategoryId.Value);
        }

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

        if (request.IsActive)
            product.Activate();
        else
            product.Deactivate();

        unitOfWork.Products.Update(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
