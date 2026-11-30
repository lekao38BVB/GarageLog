using GarageLog.Domain.Abstractions;
using GarageLog.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace GarageLog.Infrastructure.Repositories
{
    public sealed class UserRepository(DbDataSource dataSource) : IUserRepository
    {
        public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = """
            SELECT Id, Email, PasswordHash, CreatedAt
            FROM dbo.Users
            WHERE Email = @Email;
            """;

            var parameter = command.CreateParameter();
            parameter.ParameterName = "@Email";
            parameter.Value = email;
            command.Parameters.Add(parameter);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return new User
            {
                Id = reader.GetGuid(0),
                Email = reader.GetString(1),
                PasswordHash = reader.GetString(2),
                CreatedAt = ReadDateTime(reader.GetValue(3))
            };
        }

        private static DateTime ReadDateTime(object value) =>
            value switch
            {
                DateTime dateTime => dateTime,
                DateTimeOffset dateTimeOffset => dateTimeOffset.DateTime,
                _ => throw new InvalidOperationException("Unsupported user creation timestamp type.")
            };

        public async Task AddAsync(User user, CancellationToken cancellationToken = default)
        {
            await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = """
            INSERT INTO dbo.Users (Id, Email, PasswordHash, CreatedAt)
            VALUES (@Id, @Email, @PasswordHash, @CreatedAt);
            """;

            var idParameter = command.CreateParameter();
            idParameter.ParameterName = "@Id";
            idParameter.Value = user.Id;
            command.Parameters.Add(idParameter);

            var emailParameter = command.CreateParameter();
            emailParameter.ParameterName = "@Email";
            emailParameter.Value = user.Email;
            command.Parameters.Add(emailParameter);

            var passwordHashParameter = command.CreateParameter();
            passwordHashParameter.ParameterName = "@PasswordHash";
            passwordHashParameter.Value = user.PasswordHash;
            command.Parameters.Add(passwordHashParameter);

            var createdAtParameter = command.CreateParameter();
            createdAtParameter.ParameterName = "@CreatedAt";
            createdAtParameter.Value = user.CreatedAt;
            command.Parameters.Add(createdAtParameter);

            await command.ExecuteReaderAsync(cancellationToken);
        }
    }
}
