using GarageLog.Domain.Entities;

namespace GarageLog.Domain.Abstractions;

public interface IVehicleRepository
{
    Task<IReadOnlyList<Vehicle>> GetAllByOwnerAsync(
        Guid ownerId,
        CancellationToken cancellationToken = default);

    Task<Vehicle?> GetByIdAsync(
        Guid ownerId,
        Guid vehicleId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Vehicle vehicle,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        Vehicle vehicle,
        CancellationToken cancellationToken = default);

    Task<bool> SoftDeleteAsync(
        Guid ownerId,
        Guid vehicleId,
        CancellationToken cancellationToken = default);
}
