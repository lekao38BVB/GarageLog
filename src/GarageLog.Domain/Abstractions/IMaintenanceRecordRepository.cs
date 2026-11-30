using GarageLog.Domain.Entities;

namespace GarageLog.Domain.Abstractions;

public interface IMaintenanceRecordRepository
{
    Task<IReadOnlyList<MaintenanceRecord>> GetAllByVehicleAsync(
        Guid ownerId,
        Guid vehicleId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        MaintenanceRecord record,
        Guid ownerId,
        CancellationToken cancellationToken = default);
}
