using GarageLog.Application.Common;
using GarageLog.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Data.Common;
using System.Text;
using System.IdentityModel.Tokens.Jwt;

namespace GarageLog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddGarageLogInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("GarageLog")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=GarageLog;Trusted_Connection=True;TrustServerCertificate=True";

        services.AddSingleton(new SqlDataSourceFactory(connectionString));
        services.AddSingleton<DbDataSource>(serviceProvider =>
            serviceProvider.GetRequiredService<SqlDataSourceFactory>().Create());
        services.AddSingleton<IDatabaseInitializer, DatabaseInitializer>();
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        return services;
    }

    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtSettings = configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings.GetValue<string>("SecretKey") ?? throw new InvalidOperationException("JWT SecretKey is not configured.");

        services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.GetValue<string>("Issuer")
                    ?? throw new InvalidOperationException("JWT Issuer is not configured."),
                ValidateAudience = true,
                ValidAudience = jwtSettings.GetValue<string>("Audience")
                    ?? throw new InvalidOperationException("JWT Audience is not configured."),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = ctx => { return Task.CompletedTask; },
                OnTokenValidated = ctx => { return Task.CompletedTask; },
                OnAuthenticationFailed = ctx => { return Task.CompletedTask; },
                OnChallenge = ctx => { return Task.CompletedTask; },
                OnForbidden = ctx => { return Task.CompletedTask; }
            };
        });

        

        return services;
    }

    public static IServiceCollection AddJwtTokenGenerator(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtSettings = configuration.GetSection("JwtSettings");

        services.AddSingleton<JwtSettings>(_ => new JwtSettings
        {
            SecretKey = jwtSettings.GetValue<string>("SecretKey") ?? throw new InvalidOperationException("JWT SecretKey is not configured."),
            Issuer = jwtSettings.GetValue<string>("Issuer") ?? throw new InvalidOperationException("JWT Issuer is not configured."),
            Audience = jwtSettings.GetValue<string>("Audience") ?? throw new InvalidOperationException("JWT Audience is not configured."),
            ExpirationMinutes = jwtSettings.GetValue<int>("ExpirationMinutes")
        });
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        return services;
    }

    public sealed class SqlDataSourceFactory(string connectionString)
    {
        public DbDataSource Create() =>
            SqlClientFactory.Instance.CreateDataSource(connectionString);
    }

    public sealed class BCryptPasswordHasher : IPasswordHasher
    {
        public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);
        public bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
    }
}
