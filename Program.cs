var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => new {
    App = "microlend-risk-engine-dotnet-api-v50",
    Category = "Micro-Lending Risk Assessment Service",
    Tech = "C# / .NET 8 Web API",
    Status = "Online"
});

app.Run();
