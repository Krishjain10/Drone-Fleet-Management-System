using Microsoft.EntityFrameworkCore;
using DroneFleetOps.Data;
using DroneFleetOps.Data.Repositories;
using DroneFleetOps.Services;
using DroneFleetOps.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ───────────────────────────────────────────────────
// Database — EF Core with SQLite
// ───────────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ───────────────────────────────────────────────────
// Dependency Injection — Repository Layer
// ───────────────────────────────────────────────────
builder.Services.AddScoped<IDroneRepository, DroneRepository>();
builder.Services.AddScoped<IMissionRepository, MissionRepository>();
builder.Services.AddScoped<IWaypointRepository, WaypointRepository>();
builder.Services.AddScoped<IMaintenanceRepository, MaintenanceRepository>();
builder.Services.AddScoped<INoFlyZoneRepository, NoFlyZoneRepository>();
builder.Services.AddScoped<ITelemetryRepository, TelemetryRepository>();

// ───────────────────────────────────────────────────
// Dependency Injection — Service Layer
// ───────────────────────────────────────────────────
builder.Services.AddScoped<IDroneService, DroneService>();
builder.Services.AddScoped<IMissionService, MissionService>();
builder.Services.AddScoped<INoFlyZoneService, NoFlyZoneService>();
builder.Services.AddScoped<IMaintenanceScheduler, MaintenanceScheduler>();
builder.Services.AddScoped<IAirspaceValidator, AirspaceValidator>();

// Route optimizer is stateless — singleton is fine
builder.Services.AddSingleton<IRouteOptimizer, RouteOptimizer>();

// ───────────────────────────────────────────────────
// Background Service — Telemetry Simulator
// ───────────────────────────────────────────────────
builder.Services.AddHostedService<TelemetrySimulatorService>();

// ───────────────────────────────────────────────────
// MVC
// ───────────────────────────────────────────────────
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

var app = builder.Build();

// ───────────────────────────────────────────────────
// Middleware Pipeline
// ───────────────────────────────────────────────────
app.UseMiddleware<GlobalExceptionMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

// ───────────────────────────────────────────────────
// Route Configuration
// ───────────────────────────────────────────────────
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

// ───────────────────────────────────────────────────
// Auto-migrate and seed database on startup
// ───────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.Run();
