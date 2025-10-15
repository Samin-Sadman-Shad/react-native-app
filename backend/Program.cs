using Microsoft.EntityFrameworkCore;
using FarmTankMonitoring.Api.Data;
using FarmTankMonitoring.Api.Repositories.Interfaces;
using FarmTankMonitoring.Api.Repositories.Implementations;
using FarmTankMonitoring.Api.Services.Interfaces;
using FarmTankMonitoring.Api.Services.Implementations;
using FarmTankMonitoring.Api.Mappings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Configure Entity Framework with In-Memory Database
builder.Services.AddDbContext<FarmTankDbContext>(options =>
    options.UseInMemoryDatabase("FarmTankMonitoringDb"));

// Register AutoMapper
builder.Services.AddAutoMapper(typeof(TankMappingProfile));

// Register repositories
builder.Services.AddScoped<ITankRepository, TankRepository>();
builder.Services.AddScoped<ISensorReadingRepository, SensorReadingRepository>();

// Register services
builder.Services.AddScoped<ITankService, TankService>();
builder.Services.AddScoped<ISensorReadingService, SensorReadingService>();

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Farm Tank Monitoring API",
        Version = "v1",
        Description = "API for monitoring farm water tank levels"
    });
});

// Configure CORS for React frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

var app = builder.Build();

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<FarmTankDbContext>();
    await SeedDatabase(context);
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Farm Tank Monitoring API V1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowReactApp");
app.UseAuthorization();
app.MapControllers();

app.Run();

// Database seeding method
static async Task SeedDatabase(FarmTankDbContext context)
{
    if (await context.Tanks.AnyAsync())
    {
        return; // Database already seeded
    }

    var random = new Random();
    var tanks = new List<FarmTankMonitoring.Api.Models.Tank>();
    var sensorReadings = new List<FarmTankMonitoring.Api.Models.SensorReading>();

    // Create 100 tanks
    for (int i = 1; i <= 100; i++)
    {
        var currentLevel = random.NextDouble() * 100; // Random level between 0-100L
        var tank = new FarmTankMonitoring.Api.Models.Tank
        {
            Id = i,
            Name = $"Tank {i:D3}",
            Capacity = 100.0,
            CurrentLevel = currentLevel,
            CriticalLevel = 20.0,
            WarningLevel = 30.0,
            LastUpdated = DateTime.UtcNow.AddMinutes(-random.Next(0, 120)), // Last updated within 2 hours
            IsActive = true
        };
        
        tanks.Add(tank);

        // Create some historical readings for each tank
        var baseTime = DateTime.UtcNow.AddDays(-7); // Start from 7 days ago
        for (int j = 0; j < 168; j++) // 24 hours * 7 days = 168 hourly readings
        {
            var readingTime = baseTime.AddHours(j);
            var levelVariation = (random.NextDouble() - 0.5) * 10; // ±5L variation
            var level = Math.Max(0, Math.Min(100, currentLevel + levelVariation));
            
            sensorReadings.Add(new FarmTankMonitoring.Api.Models.SensorReading
            {
                TankId = i,
                Level = level,
                Timestamp = readingTime,
                Notes = j == 167 ? "Latest reading" : null // Mark the latest reading
            });
            
            currentLevel = level; // Use this level as base for next reading
        }
    }

    await context.Tanks.AddRangeAsync(tanks);
    await context.SensorReadings.AddRangeAsync(sensorReadings);
    await context.SaveChangesAsync();
}
