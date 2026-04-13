using FluentValidation;

namespace RSMS.Application.Features.TagReads.Commands.IngestTagReads;

public sealed class IngestTagReadsCommandValidator : AbstractValidator<IngestTagReadsCommand>
{
    public IngestTagReadsCommandValidator()
    {
        RuleFor(x => x.ReaderId)
            .GreaterThan(0).WithMessage("Reader ID must be positive.");

        RuleFor(x => x.Reads)
            .NotEmpty().WithMessage("At least one read is required.");

        RuleForEach(x => x.Reads).ChildRules(read =>
        {
            read.RuleFor(r => r.EPC)
                .NotEmpty().WithMessage("EPC is required.")
                .MaximumLength(128).WithMessage("EPC must not exceed 128 characters.");
        });
    }
}
