var builder = DistributedApplication.CreateBuilder(args);

var garageLogDatabase = builder.AddConnectionString("GarageLog");
builder.AddProject<Projects.GarageLog_Identity_Api>("identity-api")
.WithReference(garageLogDatabase)
//.WithEndpoint("http", endpoint => endpoint.Port = 5296)
.WithUrlForEndpoint("http", url =>
{
    url.DisplayText = "Swagger UI (HTTP)";
    url.Url = "/swagger";
});
//.WithUrlForEndpoint("https", url =>
//{
//    url.DisplayText = "Swagger UI (HTTPS)";
//    url.Url = "/swagger";
//});

builder.AddProject<Projects.GarageLog_Api>("garage-api")
.WithReference(garageLogDatabase)
//.WithEndpoint("http", endpoint => endpoint.Port = 5223)
.WithUrlForEndpoint("http", url =>
 {
     url.DisplayText = "Swagger UI (HTTP)";
     url.Url = "/swagger";
 });
//.WithUrlForEndpoint("https", url =>
//{
//    url.DisplayText = "Swagger UI (HTTPS)";
//    url.Url = "/swagger";
//});

builder.AddExecutable(
        "garage-web",
        "npm",
        Path.Combine(builder.Environment.ContentRootPath, "..", "..", "frontend", "garagelog-web"),
        "run",
        "start",
        "--",
        "--host",
        "0.0.0.0",
        "--port",
        "4200")
    .WithHttpEndpoint(targetPort: 4200, port: 4200, name: "http", isProxied: false)
    .WithUrlForEndpoint("http", url =>
    {
        url.DisplayText = "GarageLog Web";
        url.Url = "/";
    });

builder.Build().Run();
