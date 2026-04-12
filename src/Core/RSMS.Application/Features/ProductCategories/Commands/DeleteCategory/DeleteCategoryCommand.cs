using MediatR;

namespace RSMS.Application.Features.ProductCategories.Commands.DeleteCategory;

public sealed record DeleteCategoryCommand(int Id) : IRequest;
