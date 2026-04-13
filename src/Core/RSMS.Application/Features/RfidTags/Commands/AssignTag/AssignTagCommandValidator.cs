using FluentValidation;

namespace RSMS.Application.Features.RfidTags.Commands.AssignTag;

public sealed class AssignTagCommandValidator : AbstractValidator<AssignTagCommand>
{
    public AssignTagCommandValidator()
    {
        RuleFor(x => x.EPC)
            .NotEmpty().WithMessage("EPC is required.");

        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("Product ID must be positive.");

        RuleFor(x => x.SerialNumber)
            .MaximumLength(100).WithMessage("Serial number must not exceed 100 characters.");

        RuleFor(x => x.BatchNumber)
            .MaximumLength(100).WithMessage("Batch number must not exceed 100 characters.");
    }
}
