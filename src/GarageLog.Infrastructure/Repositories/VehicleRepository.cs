using GarageLog.Domain.Abstractions;
using GarageLog.Domain.Entities;
using System.Data.Common;

namespace GarageLog.Infrastructure.Repositories;

public sealed class VehicleRepository(DbDataSource dataSource) : IVehicleRepository
{
    public async Task<IReadOnlyList<Vehicle>> GetAllByOwnerAsync(
        Guid ownerId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, OwnerId, Make, Model, [Year], CurrentMileage, IsDeleted
            FROM dbo.Vehicles
            WHERE OwnerId = @OwnerId
              AND IsDeleted = 0
            ORDER BY Id;
            """;
        AddParameter(command, "@OwnerId", ownerId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var vehicles = new List<Vehicle>();
        while (await reader.ReadAsync(cancellationToken))
        {
            vehicles.Add(ReadVehicle(reader));
        }

        return vehicles;
    }

    public async Task<Vehicle?> GetByIdAsync(
        Guid ownerId,
        Guid vehicleId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, OwnerId, Make, Model, [Year], CurrentMileage, IsDeleted
            FROM dbo.Vehicles
            WHERE Id = @VehicleId
              AND OwnerId = @OwnerId
              AND IsDeleted = 0;
            """;
        AddParameter(command, "@VehicleId", vehicleId);
        AddParameter(command, "@OwnerId", ownerId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? ReadVehicle(reader) : null;
    }

    public async Task AddAsync(
        Vehicle vehicle,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO dbo.Vehicles
                (Id, OwnerId, Make, Model, [Year], CurrentMileage, IsDeleted)
            VALUES
                (@Id, @OwnerId, @Make, @Model, @Year, @CurrentMileage, @IsDeleted);
            """;
        AddVehicleParameters(command, vehicle);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(
        Vehicle vehicle,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE dbo.Vehicles
            SET Make = @Make,
                Model = @Model,
                [Year] = @Year,
                CurrentMileage = @CurrentMileage
            WHERE Id = @Id
              AND OwnerId = @OwnerId
              AND IsDeleted = 0;
            """;
        AddParameter(command, "@Id", vehicle.Id);
        AddParameter(command, "@OwnerId", vehicle.OwnerId);
        AddParameter(command, "@Make", vehicle.Make);
        AddParameter(command, "@Model", vehicle.Model);
        AddParameter(command, "@Year", vehicle.Year);
        AddParameter(command, "@CurrentMileage", vehicle.CurrentMileage);

        return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
    }

    public async Task<bool> SoftDeleteAsync(
        Guid ownerId,
        Guid vehicleId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE dbo.Vehicles
            SET IsDeleted = 1
            WHERE Id = @VehicleId
              AND OwnerId = @OwnerId
              AND IsDeleted = 0;
            """;
        AddParameter(command, "@VehicleId", vehicleId);
        AddParameter(command, "@OwnerId", ownerId);

        return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
    }

    private static Vehicle ReadVehicle(DbDataReader reader) =>
        Vehicle.Create(
            reader.GetGuid(0),
            reader.GetGuid(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetInt32(4),
            reader.GetInt32(5));

    private static void AddVehicleParameters(DbCommand command, Vehicle vehicle)
    {
        AddParameter(command, "@Id", vehicle.Id);
        AddParameter(command, "@OwnerId", vehicle.OwnerId);
        AddParameter(command, "@Make", vehicle.Make);
        AddParameter(command, "@Model", vehicle.Model);
        AddParameter(command, "@Year", vehicle.Year);
        AddParameter(command, "@CurrentMileage", vehicle.CurrentMileage);
        AddParameter(command, "@IsDeleted", vehicle.IsDeleted);
    }

    private static void AddParameter(DbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}
