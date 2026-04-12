using FluentValidation;

namespace RSMS.Application.Features.Warehouses.Commands.UpdateLocation;

public sealed class UpdateLocationCommandValidator : AbstractValidator<UpdateLocationCommand>
{
    public UpdateLocationCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.WarehouseId).GreaterThan(0);
        RuleFor(x => x.ZoneId).GreaterThan(0);

        RuleFor(x => x.LocationCode)
            .NotEmpty().WithMessage("Location code is required.")
            .MaximumLength(50).WithMessage("Location code must not exceed 50 characters.");

        RuleFor(x => x.LocationType).IsInEnum().WithMessage("Invalid location type.");

        RuleFor(x => x.MaxCapacity)
            .GreaterThan(0).WithMessage("Max capacity must be positive.");
    }
}
