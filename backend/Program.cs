using InfraPulse.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
//
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

// InfraPulse health-check endpoint
app.MapGet("/api/health", () =>
    Results.Ok("Healthy"));

app.MapGet("api/health/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

// Temporary in-memory application storage
var applications = new List<InfraPulse.Api.Models.Application>();

// GET: Retrieve all applications
app.MapGet("/api/applications", () =>
{
    return Results.Ok(applications);
});

// GET: Retrieve an application by ID
app.MapGet("/api/applications/{id:guid}", (Guid id) =>
{
    var application = applications.FirstOrDefault(a => a.Id == id);

    return application is null
        ? Results.NotFound()
        : Results.Ok(application);
});

// POST: Register a new application
app.MapPost("/api/applications", (InfraPulse.Api.Models.Application application) =>
{
    if (string.IsNullOrWhiteSpace(application.Name) ||
        string.IsNullOrWhiteSpace(application.RepositoryUrl))
    {
        return Results.BadRequest("Name and RepositoryUrl are required.");
    }

    application.Id = Guid.NewGuid();
    application.Status = "Pending";
    application.CreatedAt = DateTime.UtcNow;

    applications.Add(application);

    return Results.Created($"/api/applications/{application.Id}", application);
});

// PUT: Update an existing application
app.MapPut("/api/applications/{id:guid}",
    (Guid id, InfraPulse.Api.Models.Application updatedApplication) =>
{
    var application = applications.FirstOrDefault(a => a.Id == id);

    if (application is null)
    {
        return Results.NotFound();
    }

    if (string.IsNullOrWhiteSpace(updatedApplication.Name) ||
        string.IsNullOrWhiteSpace(updatedApplication.RepositoryUrl))
    {
        return Results.BadRequest("Name and RepositoryUrl are required.");
    }

    application.Name = updatedApplication.Name;
    application.RepositoryUrl = updatedApplication.RepositoryUrl;

    return Results.Ok(application);
});

// DELETE: Remove an application
app.MapDelete("/api/applications/{id:guid}", (Guid id) =>
{
    var application = applications.FirstOrDefault(a => a.Id == id);

    if (application is null)
    {
        return Results.NotFound();
    }

    applications.Remove(application);

    return Results.NoContent();
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
