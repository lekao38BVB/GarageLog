using GarageLog.Application.Abstractions;
using GarageLog.Domain.Abstractions;
using GarageLog.Domain.Entities;

namespace GarageLog.Application.MaintenanceRecords;

public sealed class GetMaintenanceRecordsHandler(
    IVehicleRepository vehicles,
    IMaintenanceRecordRepository records)
    : IRequestHandler<GetMaintenanceRecordsRequest, IReadOnlyList<MaintenanceRecordResponse>?>
{
    public async Task<IReadOnlyList<MaintenanceRecordResponse>?> HandleAsync(
        GetMaintenanceRecordsRequest request,
        CancellationToken cancellationToken = default)
    {
        var vehicle = await vehicles.GetByIdAsync(
            request.OwnerId,
            request.VehicleId,
            cancellationToken);

        if (vehicle is null)
        {
            return null;
        }

        var result = await records.GetAllByVehicleAsync(
            request.OwnerId,
            request.VehicleId,
            cancellationToken);
        return result.Select(MaintenanceRecordResponse.From).ToList();
    }
}

public sealed class CreateMaintenanceRecordHandler(
    IVehicleRepository vehicles,
    IMaintenanceRecordRepository records)
    : IRequestHandler<CreateMaintenanceRecordRequest, MaintenanceRecordResponse?>
{
    public async Task<MaintenanceRecordResponse?> HandleAsync(
        CreateMaintenanceRecordRequest request,
        CancellationToken cancellationToken = default)
    {
        var vehicle = await vehicles.GetByIdAsync(
            request.OwnerId,
            request.VehicleId,
            cancellationToken);

        if (vehicle is null)
        {
            return null;
        }

        var record = new MaintenanceRecord
        {
            Id = Guid.NewGuid(),
            VehicleId = request.VehicleId,
            Description = request.Description,
            Category = request.Category,
            Cost = request.Cost,
            Mileage = request.Mileage,
            ServiceDate = request.ServiceDate
        };
        await records.AddAsync(record, request.OwnerId, cancellationToken);

        vehicle.UpdateDetails(
            vehicle.Make,
            vehicle.Model,
            vehicle.Year,
            request.Mileage);
        await vehicles.UpdateAsync(vehicle, cancellationToken);

        return MaintenanceRecordResponse.From(record);
    }
}
