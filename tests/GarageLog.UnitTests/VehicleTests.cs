using GarageLog.Domain;
using GarageLog.Domain.Entities;

namespace GarageLog.UnitTests;

public sealed class VehicleTests
{
    [Fact]
    public void UpdateMileage_RejectsRollback()
    {
        var vehicle = Vehicle.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test",
            "Car",
            2025,
            0);
        vehicle.UpdateMileage(100);

        var exception = Assert.Throws<DomainException>(() => vehicle.UpdateMileage(99));

        Assert.Equal("Vehicle mileage cannot decrease.", exception.Message);
    }

    [Fact]
    public void UpdateDetails_ChangesVehicleDetailsAndMileage()
    {
        var vehicle = Vehicle.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test",
            "Car",
            2025,
            100);

        vehicle.UpdateDetails("Updated", "SUV", 2026, 250);

        Assert.Equal("Updated", vehicle.Make);
        Assert.Equal("SUV", vehicle.Model);
        Assert.Equal(2026, vehicle.Year);
        Assert.Equal(250, vehicle.CurrentMileage);
    }

    [Fact]
    public void Delete_MarksVehicleAsDeleted()
    {
        var vehicle = Vehicle.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test",
            "Car",
            2025,
            0);

        vehicle.Delete();

        Assert.True(vehicle.IsDeleted);
    }
}
