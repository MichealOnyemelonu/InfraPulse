using Microsoft.EntityFrameworkCore;
using InfraPulse.Api.Data;

using InfraPulse.Api.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string is not configured.");

builder.Services.AddDbContext<InfraPulseDbContext>(options =>
    options.UseNpgsql(connectionString));

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
//
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "InfraPulse API v1");
    });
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
app.MapGet("/api/applications",
    async (InfraPulseDbContext db) =>
{
    var applications = await db.Applications.ToListAsync();

    return Results.Ok(applications);
});

// GET: Retrieve an application by ID
app.MapGet("/api/applications/{id:guid}",
    async (Guid id, InfraPulseDbContext db) =>
{
    var application = await db.Applications.FindAsync(id);

    return application is null
        ? Results.NotFound()
        : Results.Ok(application);
});

// POST: Register a new application
app.MapPost("/api/applications",
    async (InfraPulse.Api.Models.Application application,
           InfraPulseDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(application.Name) ||
        string.IsNullOrWhiteSpace(application.RepositoryUrl))
    {
        return Results.BadRequest(
            "Name and RepositoryUrl are required.");
    }

    application.Id = Guid.NewGuid();
    application.Status = "Pending";
    application.CreatedAt = DateTime.UtcNow;

    db.Applications.Add(application);

    await db.SaveChangesAsync();

    return Results.Created(
        $"/api/applications/{application.Id}",
        application);
});

// PUT: Update an existing application
app.MapPut("/api/applications/{id:guid}",
    async (Guid id,
           InfraPulse.Api.Models.Application updatedApplication,
           InfraPulseDbContext db) =>
{
    var application = await db.Applications.FindAsync(id);

    if (application is null)
    {
        return Results.NotFound();
    }

    if (string.IsNullOrWhiteSpace(updatedApplication.Name) ||
        string.IsNullOrWhiteSpace(updatedApplication.RepositoryUrl))
    {
        return Results.BadRequest(
            "Name and RepositoryUrl are required.");
    }

    application.Name = updatedApplication.Name;
    application.RepositoryUrl = updatedApplication.RepositoryUrl;

    await db.SaveChangesAsync();

    return Results.Ok(application);
});

// DELETE: Remove an application
app.MapDelete("/api/applications/{id:guid}",
    async (Guid id, InfraPulseDbContext db) =>
{
    var application = await db.Applications.FindAsync(id);

    if (application is null)
    {
        return Results.NotFound();
    }

    db.Applications.Remove(application);

    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
