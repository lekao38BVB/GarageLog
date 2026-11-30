using GarageLog.Application.Abstractions;
using GarageLog.Domain.Entities;

namespace GarageLog.Application.MaintenanceRecords;

public sealed record GetMaintenanceRecordsRequest(
    Guid OwnerId,
    Guid VehicleId)
    : IRequest<IReadOnlyList<MaintenanceRecordResponse>?>;

public sealed record CreateMaintenanceRecordRequest(
    Guid OwnerId,
    Guid VehicleId,
    string Description,
    MaintenanceCategory Category,
    decimal Cost,
    int Mileage,
    DateTime ServiceDate)
    : IRequest<MaintenanceRecordResponse?>;

public sealed record CreateMaintenanceRecordBody(
    string Description,
    MaintenanceCategory Category,
    decimal Cost,
    int Mileage,
    DateTime ServiceDate);
