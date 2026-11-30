namespace GarageLog.Domain.Entities;

public sealed class Vehicle
{
    public Guid Id { get; init; }
    public Guid OwnerId { get; init; }
    public string Make { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;
    public int Year { get; private set; }
    public int CurrentMileage { get; private set; }
    public bool IsDeleted { get; private set; }

    public static Vehicle Create(
        Guid id,
        Guid ownerId,
        string make,
        string model,
        int year,
        int mileage)
    {
        var vehicle = new Vehicle
        {
            Id = id,
            OwnerId = ownerId,
            Make = make,
            Model = model,
            Year = year
        };
        vehicle.UpdateMileage(mileage);
        return vehicle;
    }

    public void UpdateDetails(string make, string model, int year, int mileage)
    {
        Make = make;
        Model = model;
        Year = year;
        UpdateMileage(mileage);
    }

    public void Delete() => IsDeleted = true;

    public void UpdateMileage(int mileage)
    {
        if (mileage < CurrentMileage)
        {
            throw new DomainException("Vehicle mileage cannot decrease.");
        }

        CurrentMileage = mileage;
    }
}
