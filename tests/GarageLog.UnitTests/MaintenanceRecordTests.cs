using FluentValidation;
using GarageLog.Application.MaintenanceRecords;
using GarageLog.Domain.Abstractions;
using GarageLog.Domain.Entities;

namespace GarageLog.UnitTests;

public sealed class MaintenanceRecordTests
{
    [Fact]
    public async Task Create_DoesNotPersistForAnUnownedVehicle()
    {
        var vehicles = new TestVehicleRepository();
        var records = new TestMaintenanceRecordRepository();
        var handler = new CreateMaintenanceRecordHandler(vehicles, records);

        var result = await handler.HandleAsync(new CreateMaintenanceRecordRequest(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Oil change",
            MaintenanceCategory.Fluids,
            89.99m,
            1000,
            new DateTime(2026, 1, 15)));

        Assert.Null(result);
        Assert.Empty(records.Items);
    }

    [Fact]
    public async Task Create_ReturnsAndPersistsTheCreatedRecord()
    {
        var ownerId = Guid.NewGuid();
        var vehicleId = Guid.NewGuid();
        var vehicles = new TestVehicleRepository(
            Vehicle.Create(vehicleId, ownerId, "Test", "Car", 2026, 1000));
        var records = new TestMaintenanceRecordRepository();
        var handler = new CreateMaintenanceRecordHandler(vehicles, records);
        var serviceDate = new DateTime(2026, 2, 20);

        var result = await handler.HandleAsync(new CreateMaintenanceRecordRequest(
            ownerId,
            vehicleId,
            "Oil change",
            MaintenanceCategory.Fluids,
            89.99m,
            1000,
            serviceDate));

        Assert.NotNull(result);
        Assert.Equal(vehicleId, result.VehicleId);
        Assert.Equal(serviceDate, result.ServiceDate);
        Assert.Single(records.Items);
    }

    [Fact]
    public async Task Validator_RejectsInvalidMaintenanceValues()
    {
        var validator = new CreateMaintenanceRecordValidator();
        var request = new CreateMaintenanceRecordRequest(
            Guid.Empty,
            Guid.Empty,
            string.Empty,
            (MaintenanceCategory)99,
            -1,
            -1,
            default);

        var result = await validator.ValidateAsync(request);

        Assert.False(result.IsValid);
        Assert.True(result.Errors.Count >= 7);
    }

    private sealed class TestVehicleRepository(params Vehicle[] vehicles) : IVehicleRepository
    {
        private readonly List<Vehicle> _vehicles = vehicles.ToList();

        public Task<IReadOnlyList<Vehicle>> GetAllByOwnerAsync(
            Guid ownerId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Vehicle>>(
                _vehicles.Where(v => v.OwnerId == ownerId && !v.IsDeleted).ToList());

        public Task<Vehicle?> GetByIdAsync(
            Guid ownerId,
            Guid vehicleId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(_vehicles.SingleOrDefault(
                v => v.OwnerId == ownerId && v.Id == vehicleId && !v.IsDeleted));

        public Task AddAsync(Vehicle vehicle, CancellationToken cancellationToken = default)
        {
            _vehicles.Add(vehicle);
            return Task.CompletedTask;
        }

        public Task<bool> UpdateAsync(Vehicle vehicle, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);

        public Task<bool> SoftDeleteAsync(
            Guid ownerId,
            Guid vehicleId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(false);
    }

    private sealed class TestMaintenanceRecordRepository : IMaintenanceRecordRepository
    {
        public List<MaintenanceRecord> Items { get; } = [];

        public Task<IReadOnlyList<MaintenanceRecord>> GetAllByVehicleAsync(
            Guid ownerId,
            Guid vehicleId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<MaintenanceRecord>>(
                Items.Where(r => r.VehicleId == vehicleId).ToList());

        public Task AddAsync(
            MaintenanceRecord record,
            Guid ownerId,
            CancellationToken cancellationToken = default)
        {
            Items.Add(record);
            return Task.CompletedTask;
        }
    }
}
