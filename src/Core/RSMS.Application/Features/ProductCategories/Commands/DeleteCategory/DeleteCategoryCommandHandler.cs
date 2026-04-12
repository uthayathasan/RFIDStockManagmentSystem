using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.ProductCategories.Commands.DeleteCategory;

public sealed class DeleteCategoryCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCategoryCommand>
{
    public async Task Handle(
        DeleteCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var category = await unitOfWork.ProductCategories.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(ProductCategory), request.Id);

        var hasProducts = await unitOfWork.Products
            .ExistsAsync(p => p.CategoryId == request.Id, cancellationToken);
        if (hasProducts)
            throw new BusinessRuleException("Cannot delete a category that has products assigned to it.");

        var hasSubCategories = await unitOfWork.ProductCategories
            .ExistsAsync(c => c.ParentCategoryId == request.Id, cancellationToken);
        if (hasSubCategories)
            throw new BusinessRuleException("Cannot delete a category that has sub-categories.");

        unitOfWork.ProductCategories.Remove(category);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
