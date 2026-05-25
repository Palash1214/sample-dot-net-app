var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello from Dockerized .NET App!");

app.MapGet("/health", () => new { status = "healthy" });

app.Run();
