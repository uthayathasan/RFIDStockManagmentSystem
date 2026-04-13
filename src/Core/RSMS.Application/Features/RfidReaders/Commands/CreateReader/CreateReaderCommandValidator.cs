using FluentValidation;

namespace RSMS.Application.Features.RfidReaders.Commands.CreateReader;

public sealed class CreateReaderCommandValidator : AbstractValidator<CreateReaderCommand>
{
    public CreateReaderCommandValidator()
    {
        RuleFor(x => x.WarehouseId)
            .GreaterThan(0).WithMessage("Warehouse ID must be positive.");

        RuleFor(x => x.SerialNumber)
            .NotEmpty().WithMessage("Serial number is required.")
            .MaximumLength(100).WithMessage("Serial number must not exceed 100 characters.");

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
