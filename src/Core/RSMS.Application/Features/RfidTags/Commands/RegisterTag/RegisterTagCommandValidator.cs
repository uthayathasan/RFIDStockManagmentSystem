using FluentValidation;

namespace RSMS.Application.Features.RfidTags.Commands.RegisterTag;

public sealed class RegisterTagCommandValidator : AbstractValidator<RegisterTagCommand>
{
    public RegisterTagCommandValidator()
    {
        RuleFor(x => x.EPC)
            .NotEmpty().WithMessage("EPC is required.")
            .MaximumLength(128).WithMessage("EPC must not exceed 128 characters.");

        RuleFor(x => x.TID)
            .MaximumLength(128).WithMessage("TID must not exceed 128 characters.");

        RuleFor(x => x.TagType)
            .IsInEnum().WithMessage("Invalid tag type.");
    }
}
