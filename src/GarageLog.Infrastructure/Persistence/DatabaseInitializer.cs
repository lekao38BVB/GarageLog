using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;

namespace GarageLog.Infrastructure.Persistence;

internal sealed class DatabaseInitializer(DbDataSource dataSource) : IDatabaseInitializer
{
    private const string DemoEmail = "demo@garagelog.local";
    private const string DemoPassword = "GarageLog123!";

    private static readonly Guid DemoUserId =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    private static readonly Guid DemoVehicleId =
        Guid.Parse("22222222-2222-2222-2222-222222222222");

    private static readonly Guid SecondDemoVehicleId =
        Guid.Parse("33333333-3333-3333-3333-333333333333");

    public async Task InitializeAsync(bool seedDevelopmentData,CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await ExecuteAsync(
            connection,
            transaction,
            """
            DECLARE @lockResult int;
            EXEC @lockResult = sp_getapplock
                @Resource = N'GarageLog.Schema',
                @LockMode = N'Exclusive',
                @LockOwner = N'Transaction',
                @LockTimeout = 30000;
            IF @lockResult < 0
                THROW 51000, 'Could not acquire the GarageLog schema lock.', 1;
            """,
            cancellationToken);

        await ExecuteAsync(connection, transaction, SchemaSql, cancellationToken);

        if (seedDevelopmentData)
        {
            await SeedAsync(connection, transaction, cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    private static async Task SeedAsync(
        DbConnection connection,
        DbTransaction transaction,
        CancellationToken cancellationToken)
    {
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(DemoPassword);

        await ExecuteAsync(
            connection,
            transaction,
            """
            INSERT INTO dbo.Users (Id, Email, PasswordHash)
            SELECT @UserId, @Email, @PasswordHash
            WHERE NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = @Email);
            """,
            cancellationToken,
            ("@UserId", DemoUserId),
            ("@Email", DemoEmail),
            ("@PasswordHash", passwordHash));

        await ExecuteAsync(
            connection,
            transaction,
            """
            INSERT INTO dbo.Vehicles (Id, OwnerId, Make, Model, [Year], CurrentMileage)
            SELECT @VehicleId, @OwnerId, @Make, @Model, @Year, @CurrentMileage
            WHERE NOT EXISTS (SELECT 1 FROM dbo.Vehicles WHERE Id = @VehicleId);

            INSERT INTO dbo.Vehicles (Id, OwnerId, Make, Model, [Year], CurrentMileage)
            SELECT @SecondVehicleId, @OwnerId, @SecondMake, @SecondModel, @SecondYear, @SecondMileage
            WHERE NOT EXISTS (SELECT 1 FROM dbo.Vehicles WHERE Id = @SecondVehicleId);
            """,
            cancellationToken,
            ("@VehicleId", DemoVehicleId),
            ("@SecondVehicleId", SecondDemoVehicleId),
            ("@OwnerId", DemoUserId),
            ("@Make", "Toyota"),
            ("@Model", "Corolla"),
            ("@Year", 2020),
            ("@CurrentMileage", 78500),
            ("@SecondMake", "Honda"),
            ("@SecondModel", "Civic"),
            ("@SecondYear", 2022),
            ("@SecondMileage", 42100));

        await ExecuteAsync(
            connection,
            transaction,
            """
            INSERT INTO dbo.MaintenanceRecords
                (Id, VehicleId, Description, Category, Cost, Mileage, ServiceDate)
            SELECT @RecordId, @VehicleId, @Description, @Category, @Cost, @Mileage, @ServiceDate
            WHERE NOT EXISTS (SELECT 1 FROM dbo.MaintenanceRecords WHERE Id = @RecordId);

            INSERT INTO dbo.MaintenanceRecords
                (Id, VehicleId, Description, Category, Cost, Mileage, ServiceDate)
            SELECT @SecondRecordId, @VehicleId, @SecondDescription, @SecondCategory,
                   @SecondCost, @SecondMileage, @SecondServiceDate
            WHERE NOT EXISTS (SELECT 1 FROM dbo.MaintenanceRecords WHERE Id = @SecondRecordId);
            """,
            cancellationToken,
            ("@RecordId", Guid.Parse("44444444-4444-4444-4444-444444444444")),
            ("@SecondRecordId", Guid.Parse("55555555-5555-5555-5555-555555555555")),
            ("@VehicleId", DemoVehicleId),
            ("@Description", "Oil and filter change"),
            ("@Category", 5),
            ("@Cost", 89.99m),
            ("@Mileage", 75000),
            ("@ServiceDate", new DateTime(2025, 6, 15)),
            ("@SecondDescription", "Brake pad replacement"),
            ("@SecondCategory", 2),
            ("@SecondCost", 320.00m),
            ("@SecondMileage", 78500),
            ("@SecondServiceDate", new DateTime(2025, 10, 4)));
    }

    private static async Task ExecuteAsync(
        DbConnection connection,
        DbTransaction transaction,
        string commandText,
        CancellationToken cancellationToken,
        params (string Name, object Value)[] parameters)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = commandText;
        command.CommandType = CommandType.Text;

        foreach (var (name, value) in parameters)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value;
            command.Parameters.Add(parameter);
        }

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private const string SchemaSql =
        """
        IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.Users
            (
                Id uniqueidentifier NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
                Email nvarchar(320) NOT NULL,
                PasswordHash nvarchar(255) NOT NULL,
                CreatedAt datetime NOT NULL
                    CONSTRAINT DF_Users_CreatedAt DEFAULT SYSDATETIME(),
                CONSTRAINT UQ_Users_Email UNIQUE (Email)
            );
        END;

        IF OBJECT_ID(N'dbo.Vehicles', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.Vehicles
            (
                Id uniqueidentifier NOT NULL CONSTRAINT PK_Vehicles PRIMARY KEY,
                OwnerId uniqueidentifier NOT NULL,
                Make nvarchar(100) NOT NULL,
                Model nvarchar(100) NOT NULL,
                [Year] int NOT NULL,
                CurrentMileage int NOT NULL CONSTRAINT DF_Vehicles_CurrentMileage DEFAULT 0,
                IsDeleted bit NOT NULL CONSTRAINT DF_Vehicles_IsDeleted DEFAULT 0,
                CONSTRAINT FK_Vehicles_Users FOREIGN KEY (OwnerId)
                    REFERENCES dbo.Users (Id) ON DELETE CASCADE,
                CONSTRAINT CK_Vehicles_Year CHECK ([Year] BETWEEN 1886 AND 2100),
                CONSTRAINT CK_Vehicles_CurrentMileage CHECK (CurrentMileage >= 0)
            );
        END;

        IF COL_LENGTH(N'dbo.Vehicles', N'IsDeleted') IS NULL
        BEGIN
            ALTER TABLE dbo.Vehicles
                ADD IsDeleted bit NOT NULL
                    CONSTRAINT DF_Vehicles_IsDeleted DEFAULT 0 WITH VALUES;
        END;

        IF OBJECT_ID(N'dbo.MaintenanceRecords', N'U') IS NULL
        BEGIN
            CREATE TABLE dbo.MaintenanceRecords
            (
                Id uniqueidentifier NOT NULL CONSTRAINT PK_MaintenanceRecords PRIMARY KEY,
                VehicleId uniqueidentifier NOT NULL,
                Description nvarchar(500) NOT NULL,
                Category int NOT NULL,
                Cost decimal(18, 2) NOT NULL,
                Mileage int NOT NULL,
                ServiceDate date NOT NULL,
                CONSTRAINT FK_MaintenanceRecords_Vehicles FOREIGN KEY (VehicleId)
                    REFERENCES dbo.Vehicles (Id) ON DELETE CASCADE,
                CONSTRAINT CK_MaintenanceRecords_Category CHECK (Category BETWEEN 0 AND 5),
                CONSTRAINT CK_MaintenanceRecords_Cost CHECK (Cost >= 0),
                CONSTRAINT CK_MaintenanceRecords_Mileage CHECK (Mileage >= 0)
            );
        END;

        IF NOT EXISTS
        (
            SELECT 1
            FROM sys.indexes
            WHERE name = N'IX_Vehicles_OwnerId'
              AND object_id = OBJECT_ID(N'dbo.Vehicles')
        )
            CREATE INDEX IX_Vehicles_OwnerId ON dbo.Vehicles (OwnerId);

        IF NOT EXISTS
        (
            SELECT 1
            FROM sys.indexes
            WHERE name = N'IX_MaintenanceRecords_VehicleId_ServiceDate'
              AND object_id = OBJECT_ID(N'dbo.MaintenanceRecords')
        )
            CREATE INDEX IX_MaintenanceRecords_VehicleId_ServiceDate
                ON dbo.MaintenanceRecords (VehicleId, ServiceDate DESC);
        """;
}
