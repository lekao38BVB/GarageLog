using GarageLog.Domain.Entities;

namespace GarageLog.Application.MaintenanceRecords;

public sealed record MaintenanceRecordResponse(
    Guid Id,
    Guid VehicleId,
    string Description,
    MaintenanceCategory Category,
    decimal Cost,
    int Mileage,
    DateTime ServiceDate)
{
    public static MaintenanceRecordResponse From(MaintenanceRecord record) =>
        new(
            record.Id,
            record.VehicleId,
            record.Description,
            record.Category,
            record.Cost,
            record.Mileage,
            record.ServiceDate);
}
