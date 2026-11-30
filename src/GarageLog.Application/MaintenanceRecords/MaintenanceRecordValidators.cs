using FluentValidation;

namespace GarageLog.Application.MaintenanceRecords;

public sealed class GetMaintenanceRecordsValidator
    : AbstractValidator<GetMaintenanceRecordsRequest>
{
    public GetMaintenanceRecordsValidator()
    {
        RuleFor(x => x.OwnerId).NotEmpty();
        RuleFor(x => x.VehicleId).NotEmpty();
    }
}

public sealed class CreateMaintenanceRecordValidator
    : AbstractValidator<CreateMaintenanceRecordRequest>
{
    public CreateMaintenanceRecordValidator()
    {
        RuleFor(x => x.OwnerId).NotEmpty();
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Category).IsInEnum();
        RuleFor(x => x.Cost).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Mileage).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ServiceDate).NotEmpty();
    }
}
