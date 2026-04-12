using FluentValidation;

namespace RSMS.Application.Features.Warehouses.Commands.UpdateZone;

public sealed class UpdateZoneCommandValidator : AbstractValidator<UpdateZoneCommand>
{
    public UpdateZoneCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.WarehouseId).GreaterThan(0);

        RuleFor(x => x.ZoneCode)
            .NotEmpty().WithMessage("Zone code is required.")
            .MaximumLength(20).WithMessage("Zone code must not exceed 20 characters.");

        RuleFor(x => x.ZoneType).IsInEnum().WithMessage("Invalid zone type.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");

        RuleFor(x => x.Capacity)
            .GreaterThan(0).WithMessage("Capacity must be positive.");
    }
}
