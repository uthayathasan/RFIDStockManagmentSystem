using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.ProductCategories.Commands.UpdateCategory;

public sealed class UpdateCategoryCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateCategoryCommand>
{
    public async Task Handle(
        UpdateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var category = await unitOfWork.ProductCategories.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(ProductCategory), request.Id);

        if (await unitOfWork.ProductCategories.CodeExistsAsync(request.Code, request.Id, cancellationToken))
            throw new ConflictException($"A category with code '{request.Code}' already exists.");

        if (request.ParentCategoryId.HasValue)
        {
            var parentExists = await unitOfWork.ProductCategories
                .ExistsAsync(c => c.Id == request.ParentCategoryId.Value, cancellationToken);
            if (!parentExists)
                throw new NotFoundException(nameof(ProductCategory), request.ParentCategoryId.Value);
        }

        category.Update(request.Code, request.Name, request.ParentCategoryId);

        unitOfWork.ProductCategories.Update(category);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
