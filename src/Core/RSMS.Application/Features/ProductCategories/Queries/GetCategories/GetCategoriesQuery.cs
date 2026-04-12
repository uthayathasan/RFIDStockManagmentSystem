using MediatR;

namespace RSMS.Application.Features.ProductCategories.Queries.GetCategories;

public sealed record GetCategoriesQuery : IRequest<IReadOnlyList<CategoryDto>>;
