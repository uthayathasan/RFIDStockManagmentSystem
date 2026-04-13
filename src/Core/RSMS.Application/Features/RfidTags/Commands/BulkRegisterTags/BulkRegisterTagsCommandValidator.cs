using FluentValidation;

namespace RSMS.Application.Features.RfidTags.Commands.BulkRegisterTags;

public sealed class BulkRegisterTagsCommandValidator : AbstractValidator<BulkRegisterTagsCommand>
{
    public BulkRegisterTagsCommandValidator()
    {
        RuleFor(x => x.Tags)
            .NotEmpty().WithMessage("At least one tag is required.");

        RuleForEach(x => x.Tags).ChildRules(tag =>
        {
            tag.RuleFor(t => t.EPC)
                .NotEmpty().WithMessage("EPC is required.")
                .MaximumLength(128).WithMessage("EPC must not exceed 128 characters.");

            tag.RuleFor(t => t.TagType)
                .IsInEnum().WithMessage("Invalid tag type.");
        });
    }
}
