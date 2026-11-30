using GarageLog.Application;
using GarageLog.Application.Abstractions;
using GarageLog.Application.Auth;
using GarageLog.Application.Common;
using GarageLog.Domain.Abstractions;
using GarageLog.Infrastructure;
using GarageLog.Infrastructure.Persistence;
using GarageLog.Infrastructure.Repositories;
using GarageLog.ServiceDefaults;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddGarageLogApplication();
builder.Services.AddGarageLogInfrastructure(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddJwtTokenGenerator(builder.Configuration);
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRequestHandler<LoginRequest, AccessTokenResponse>, LoginUserHandler>();
builder.Services.AddScoped<IRequestHandler<CreateUserRequest, CreateUserResponse>, CreateUserHandler>();
builder.Services.AddAuthorization();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "GarageLog Identity API",
        Version = "v1",
        Description = "User registration and authentication API."
    });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter a valid JWT access token."
    });
});

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    await app.Services
        .GetRequiredService<IDatabaseInitializer>()
        .InitializeAsync(seedDevelopmentData: true);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapDefaultEndpoints();
app.Run();

public partial class Program;
