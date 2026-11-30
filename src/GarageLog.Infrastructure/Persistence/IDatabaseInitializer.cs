namespace GarageLog.Infrastructure.Persistence;

public interface IDatabaseInitializer
{
    Task InitializeAsync(bool seedDevelopmentData, CancellationToken cancellationToken = default);
}
