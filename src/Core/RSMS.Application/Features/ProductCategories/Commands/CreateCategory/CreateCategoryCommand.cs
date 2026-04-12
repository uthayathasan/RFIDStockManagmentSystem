using MediatR;

namespace RSMS.Application.Features.ProductCategories.Commands.CreateCategory;

public sealed record CreateCategoryCommand(
    string Code,
    string Name,
    int? ParentCategoryId) : IRequest<int>;
