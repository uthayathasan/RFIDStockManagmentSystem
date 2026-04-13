using FluentValidation;

namespace RSMS.Application.Features.RfidReaders.Commands.UpdateReader;

public sealed class UpdateReaderCommandValidator : AbstractValidator<UpdateReaderCommand>
{
    public UpdateReaderCommandValidator()
    {
        RuleFor(x => x.ReaderType)
            .IsInEnum().WithMessage("Invalid reader type.");

        RuleFor(x => x.Manufacturer)
            .MaximumLength(100).WithMessage("Manufacturer must not exceed 100 characters.");

        RuleFor(x => x.Model)
            .MaximumLength(100).WithMessage("Model must not exceed 100 characters.");

        RuleFor(x => x.IpAddress)
            .MaximumLength(45).WithMessage("IP address must not exceed 45 characters.");

        RuleFor(x => x.Port)
            .InclusiveBetween(1, 65535).When(x => x.Port.HasValue)
            .WithMessage("Port must be between 1 and 65535.");

        RuleFor(x => x.AntennaCount)
            .GreaterThan(0).WithMessage("Antenna count must be at least 1.");
    }
}
