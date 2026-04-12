using MediatR;
using RSMS.Application.Common.Exceptions;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.ProductCategories.Commands.CreateCategory;

public sealed class CreateCategoryCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCategoryCommand, int>
{
    public async Task<int> Handle(
        CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        if (await unitOfWork.ProductCategories.CodeExistsAsync(request.Code, null, cancellationToken))
            throw new ConflictException($"A category with code '{request.Code}' already exists.");

        if (request.ParentCategoryId.HasValue)
        {
            var parentExists = await unitOfWork.ProductCategories
                .ExistsAsync(c => c.Id == request.ParentCategoryId.Value, cancellationToken);
            if (!parentExists)
                throw new NotFoundException(nameof(ProductCategory), request.ParentCategoryId.Value);
        }

        var category = new ProductCategory(request.Code, request.Name, request.ParentCategoryId);

        await unitOfWork.ProductCategories.AddAsync(category, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return category.Id;
    }
}
