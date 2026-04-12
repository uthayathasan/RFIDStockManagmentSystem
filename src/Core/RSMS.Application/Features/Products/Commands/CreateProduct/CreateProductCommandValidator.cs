using FluentValidation;

namespace RSMS.Application.Features.Products.Commands.CreateProduct;

public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.SKU)
            .NotEmpty().WithMessage("SKU is required.")
            .MaximumLength(50).WithMessage("SKU must not exceed 50 characters.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters.");

        RuleFor(x => x.SubCategory)
            .MaximumLength(100).WithMessage("Sub-category must not exceed 100 characters.");

        RuleFor(x => x.Brand)
            .MaximumLength(100).WithMessage("Brand must not exceed 100 characters.");

        RuleFor(x => x.UnitOfMeasure)
            .MaximumLength(20).WithMessage("Unit of measure must not exceed 20 characters.");

        RuleFor(x => x.UnitPrice)
            .GreaterThanOrEqualTo(0).WithMessage("Unit price must be non-negative.");

        RuleFor(x => x.CostPrice)
            .GreaterThanOrEqualTo(0).WithMessage("Cost price must be non-negative.");

        RuleFor(x => x.Weight)
            .GreaterThan(0).When(x => x.Weight.HasValue)
            .WithMessage("Weight must be positive.");

        RuleFor(x => x.ReorderLevel)
            .GreaterThanOrEqualTo(0).WithMessage("Reorder level must be non-negative.");

        RuleFor(x => x.ReorderQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("Reorder quantity must be non-negative.");

        RuleFor(x => x.LeadTimeDays)
            .GreaterThan(0).When(x => x.LeadTimeDays.HasValue)
            .WithMessage("Lead time must be positive.");

        RuleFor(x => x.Barcode)
            .MaximumLength(50).WithMessage("Barcode must not exceed 50 characters.");

        RuleFor(x => x.ImageUrl)
            .MaximumLength(500).WithMessage("Image URL must not exceed 500 characters.");

        RuleFor(x => x.DimensionUnit)
            .MaximumLength(10)
            .When(x => x.DimensionUnit is not null)
            .WithMessage("Dimension unit must not exceed 10 characters.");
    }
}
