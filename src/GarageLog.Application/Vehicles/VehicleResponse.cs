using GarageLog.Domain.Entities;

namespace GarageLog.Application.Vehicles;

public sealed record VehicleResponse(
    Guid Id,
    Guid OwnerId,
    string Make,
    string Model,
    int Year,
    int CurrentMileage)
{
    public static VehicleResponse From(Vehicle vehicle) =>
        new(
            vehicle.Id,
            vehicle.OwnerId,
            vehicle.Make,
            vehicle.Model,
            vehicle.Year,
            vehicle.CurrentMileage);
}
