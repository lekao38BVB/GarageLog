using GarageLog.Domain.Abstractions;
using GarageLog.Domain.Entities;
using System.Data;
using System.Data.Common;

namespace GarageLog.Infrastructure.Repositories;

public sealed class MaintenanceRecordRepository(DbDataSource dataSource)
    : IMaintenanceRecordRepository
{
    public async Task<IReadOnlyList<MaintenanceRecord>> GetAllByVehicleAsync(
        Guid ownerId,
        Guid vehicleId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT r.Id, r.VehicleId, r.Description, r.Category,
                   r.Cost, r.Mileage, r.ServiceDate
            FROM dbo.MaintenanceRecords AS r
            INNER JOIN dbo.Vehicles AS v ON v.Id = r.VehicleId
            WHERE r.VehicleId = @VehicleId
              AND v.OwnerId = @OwnerId
              AND v.IsDeleted = 0
            ORDER BY r.ServiceDate DESC, r.Id;
            """;
        AddParameter(command, "@VehicleId", vehicleId);
        AddParameter(command, "@OwnerId", ownerId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var records = new List<MaintenanceRecord>();
        while (await reader.ReadAsync(cancellationToken))
        {
            records.Add(ReadRecord(reader));
        }

        return records;
    }

    public async Task AddAsync(
        MaintenanceRecord record,
        Guid ownerId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO dbo.MaintenanceRecords
                (Id, VehicleId, Description, Category, Cost, Mileage, ServiceDate)
            SELECT @Id, @VehicleId, @Description, @Category, @Cost, @Mileage, @ServiceDate
            WHERE EXISTS
            (
                SELECT 1
                FROM dbo.Vehicles
                WHERE Id = @VehicleId
                  AND OwnerId = @OwnerId
                  AND IsDeleted = 0
            );
            """;
        AddParameter(command, "@Id", record.Id);
        AddParameter(command, "@VehicleId", record.VehicleId);
        AddParameter(command, "@OwnerId", ownerId);
        AddParameter(command, "@Description", record.Description);
        AddParameter(command, "@Category", (int)record.Category);
        AddParameter(command, "@Cost", record.Cost);
        AddParameter(command, "@Mileage", record.Mileage);
        AddParameter(command, "@ServiceDate", record.ServiceDate, DbType.Date);

        if (await command.ExecuteNonQueryAsync(cancellationToken) != 1)
        {
            throw new InvalidOperationException("The maintenance record vehicle is not accessible.");
        }
    }

    private static MaintenanceRecord ReadRecord(DbDataReader reader) =>
        new()
        {
            Id = reader.GetGuid(0),
            VehicleId = reader.GetGuid(1),
            Description = reader.GetString(2),
            Category = (MaintenanceCategory)reader.GetInt32(3),
            Cost = reader.GetDecimal(4),
            Mileage = reader.GetInt32(5),
            ServiceDate = reader.GetDateTime(6)
        };

    private static void AddParameter(
        DbCommand command,
        string name,
        object value,
        DbType? type = null)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        if (type.HasValue)
        {
            parameter.DbType = type.Value;
        }

        command.Parameters.Add(parameter);
    }
}
