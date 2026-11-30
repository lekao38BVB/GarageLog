using GarageLog.Application;
using GarageLog.Application.Abstractions;
using GarageLog.Application.Vehicles;
using GarageLog.Application.MaintenanceRecords;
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
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
builder.Services.AddScoped<IMaintenanceRecordRepository, MaintenanceRecordRepository>();
builder.Services.AddScoped<IRequestHandler<GetAllVehiclesRequest, IReadOnlyList<VehicleResponse>>, GetAllVehiclesHandler>();
builder.Services.AddScoped<IRequestHandler<GetVehicleByIdRequest, VehicleResponse?>, GetVehicleByIdHandler>();
builder.Services.AddScoped<IRequestHandler<CreateVehicleRequest, VehicleResponse>, CreateVehicleHandler>();
builder.Services.AddScoped<IRequestHandler<UpdateVehicleRequest, VehicleResponse?>, UpdateVehicleHandler>();
builder.Services.AddScoped<IRequestHandler<DeleteVehicleRequest, bool>, DeleteVehicleHandler>();
builder.Services.AddScoped<IRequestHandler<GetMaintenanceRecordsRequest, IReadOnlyList<MaintenanceRecordResponse>?>, GetMaintenanceRecordsHandler>();
builder.Services.AddScoped<IRequestHandler<CreateMaintenanceRecordRequest, MaintenanceRecordResponse?>, CreateMaintenanceRecordHandler>();
builder.Services.AddAuthorization();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Paste your JWT token (without the 'Bearer ' prefix)."
        };

        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });

        return Task.CompletedTask;
    });
});

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "API v1");
        options.RoutePrefix = "swagger";
    });
    await app.Services
        .GetRequiredService<IDatabaseInitializer>()
        .InitializeAsync(seedDevelopmentData: true);
}

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapDefaultEndpoints();
app.Run();

public partial class Program;
