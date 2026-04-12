using MediatR;
using RSMS.Domain.Entities;
using RSMS.Domain.Interfaces;

namespace RSMS.Application.Features.ProductCategories.Queries.GetCategories;

public sealed class GetCategoriesQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetCategoriesQuery, IReadOnlyList<CategoryDto>>
{
    public async Task<IReadOnlyList<CategoryDto>> Handle(
        GetCategoriesQuery request,
        CancellationToken cancellationToken)
    {
        var categories = await unitOfWork.ProductCategories.GetWithSubCategoriesAsync(cancellationToken);
        var roots = categories.Where(c => c.ParentCategoryId is null).ToList();
        return roots.Select(MapCategory).ToList();
    }

    private static CategoryDto MapCategory(ProductCategory category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            Code = category.Code,
            Name = category.Name,
            ParentCategoryId = category.ParentCategoryId,
            ParentCategoryName = category.ParentCategory?.Name,
            ProductCount = category.Products.Count,
            SubCategories = category.SubCategories
                .Select(MapCategory)
                .ToList(),
        };
    }
}
