using MediatR;

namespace RSMS.Application.Features.ProductCategories.Commands.UpdateCategory;

public sealed class UpdateCategoryCommand : IRequest
{
    public int Id { get; set; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public int? ParentCategoryId { get; init; }
}
