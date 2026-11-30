using FluentValidation;

namespace GarageLog.Application.Vehicles;

public sealed class GetVehicleByIdValidator : AbstractValidator<GetVehicleByIdRequest>
{
    public GetVehicleByIdValidator()
    {
        RuleFor(x => x.OwnerId).NotEmpty();
        RuleFor(x => x.VehicleId).NotEmpty();
    }
}

public sealed class CreateVehicleValidator : AbstractValidator<CreateVehicleRequest>
{
    public CreateVehicleValidator()
    {
        RuleFor(x => x.OwnerId).NotEmpty();
        RuleFor(x => x.Make).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Year).InclusiveBetween(1886, 2100);
        RuleFor(x => x.CurrentMileage).GreaterThanOrEqualTo(0);
    }
}

public sealed class UpdateVehicleValidator : AbstractValidator<UpdateVehicleRequest>
{
    public UpdateVehicleValidator()
    {
        RuleFor(x => x.OwnerId).NotEmpty();
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.Make).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Year).InclusiveBetween(1886, 2100);
        RuleFor(x => x.CurrentMileage).GreaterThanOrEqualTo(0);
    }
}

public sealed class DeleteVehicleValidator : AbstractValidator<DeleteVehicleRequest>
{
    public DeleteVehicleValidator()
    {
        RuleFor(x => x.OwnerId).NotEmpty();
        RuleFor(x => x.VehicleId).NotEmpty();
    }
}
