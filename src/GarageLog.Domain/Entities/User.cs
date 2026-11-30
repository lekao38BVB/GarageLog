namespace GarageLog.Domain.Entities;

public sealed class User
{
    public Guid Id { get; init; }
    public required string Email { get; init; }
    public required string PasswordHash { get; init; }
    public DateTime CreatedAt { get; init; }


    public static User Create(
        Guid id,
        string email,
        string passwordHash)
    {
        return new User
        {
            Id = id,
            Email = email,
            PasswordHash = passwordHash,
            CreatedAt = DateTime.UtcNow
        };
    }
}
