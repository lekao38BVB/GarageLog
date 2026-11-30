namespace GarageLog.Domain.Entities;

public sealed class MaintenanceRecord
{
    public Guid Id { get; init; }
    public Guid VehicleId { get; init; }
    public required string Description { get; init; }
    public MaintenanceCategory Category { get; init; }
    public decimal Cost { get; init; }
    public int Mileage { get; init; }
    public DateTime ServiceDate { get; init; }
}
