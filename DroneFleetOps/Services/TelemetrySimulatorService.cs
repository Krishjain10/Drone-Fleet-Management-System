using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using DroneFleetOps.Models;
using DroneFleetOps.Data;
using Microsoft.EntityFrameworkCore;

namespace DroneFleetOps.Services
{
    /// <summary>
    /// Telemetry Simulator — a hosted background service that simulates drone flight.
    /// 
    /// Runs on a timer (every 3 seconds):
    /// 1. Queries all drones with Status == InFlight
    /// 2. For each, gets the current mission's waypoints in optimized order
    /// 3. Interpolates position one step toward the next waypoint (simulating ~60 km/h flight speed)
    /// 4. Decrements battery proportionally to elapsed simulated flight time
    /// 5. Writes a TelemetryLog entry
    /// 6. If drone reaches final waypoint → marks mission Completed, drone → Idle/Charging
    /// 7. If battery ≤ 15% mid-mission → marks mission Aborted, drone → Maintenance
    /// 
    /// Uses IServiceScopeFactory to create scoped DbContext instances (required for BackgroundService).
    /// </summary>
    public class TelemetrySimulatorService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<TelemetrySimulatorService> _logger;
        private readonly IRouteOptimizer _routeOptimizer;

        // Simulation parameters
        private const double DroneSpeedKmH = 60.0;        // Simulated flight speed
        private const double TickIntervalSeconds = 3.0;     // How often we update
        private const double BatteryDrainPerMinute = 1.5;   // Battery % drained per minute of flight
        private const double CriticalBatteryThreshold = 15.0;
        private const double ChargingBatteryThreshold = 20.0;
        private const double WaypointReachedThresholdKm = 0.05; // 50 meters = considered "arrived"

        public TelemetrySimulatorService(
            IServiceScopeFactory scopeFactory,
            ILogger<TelemetrySimulatorService> logger,
            IRouteOptimizer routeOptimizer)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _routeOptimizer = routeOptimizer;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Telemetry Simulator started. Tick interval: {Interval}s", TickIntervalSeconds);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await SimulateTickAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in telemetry simulation tick");
                }

                await Task.Delay(TimeSpan.FromSeconds(TickIntervalSeconds), stoppingToken);
            }

            _logger.LogInformation("Telemetry Simulator stopped.");
        }

        private async Task SimulateTickAsync()
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // Get all in-flight drones with their active missions and waypoints
            var inFlightDrones = await context.Drones
                .Where(d => d.Status == DroneStatus.InFlight)
                .ToListAsync();

            if (inFlightDrones.Count == 0) return;

            foreach (var drone in inFlightDrones)
            {
                var mission = await context.Missions
                    .Include(m => m.Waypoints.OrderBy(w => w.SequenceOrder))
                    .FirstOrDefaultAsync(m => m.DroneId == drone.Id && m.Status == MissionStatus.InProgress);

                if (mission == null || mission.Waypoints.Count == 0)
                {
                    continue;
                }

                var waypoints = mission.Waypoints.OrderBy(w => w.SequenceOrder).ToList();

                // Find the next waypoint the drone is heading toward
                var nextWaypoint = FindNextWaypoint(drone, waypoints);
                if (nextWaypoint == null)
                {
                    // Drone has reached all waypoints — complete the mission
                    await CompleteMission(context, drone, mission);
                    continue;
                }

                // Interpolate position toward the next waypoint
                MoveTowardWaypoint(drone, nextWaypoint);

                // Drain battery
                double minutesElapsed = TickIntervalSeconds / 60.0;
                drone.CurrentBatteryPercent -= BatteryDrainPerMinute * minutesElapsed;
                drone.FlightHoursTotal += TickIntervalSeconds / 3600.0;

                if (drone.CurrentBatteryPercent < 0) drone.CurrentBatteryPercent = 0;

                // Check critical battery
                if (drone.CurrentBatteryPercent <= CriticalBatteryThreshold)
                {
                    _logger.LogWarning("Drone {Name} battery critical ({Battery}%) — aborting mission",
                        drone.Name, drone.CurrentBatteryPercent);
                    await AbortMission(context, drone, mission);
                    continue;
                }

                // Write telemetry log
                context.TelemetryLogs.Add(new TelemetryLog
                {
                    DroneId = drone.Id,
                    Timestamp = DateTime.UtcNow,
                    Lat = drone.CurrentLat,
                    Lng = drone.CurrentLng,
                    BatteryPercent = drone.CurrentBatteryPercent
                });
            }

            await context.SaveChangesAsync();
        }

        private Waypoint? FindNextWaypoint(Drone drone, List<Waypoint> waypoints)
        {
            foreach (var wp in waypoints)
            {
                double dist = _routeOptimizer.HaversineDistanceKm(
                    drone.CurrentLat, drone.CurrentLng, wp.Lat, wp.Lng);

                if (dist > WaypointReachedThresholdKm)
                {
                    return wp; // This is the next waypoint to reach
                }
            }
            return null; // All waypoints reached
        }

        private void MoveTowardWaypoint(Drone drone, Waypoint target)
        {
            double distKm = _routeOptimizer.HaversineDistanceKm(
                drone.CurrentLat, drone.CurrentLng, target.Lat, target.Lng);

            // Distance the drone covers in one tick
            double tickDistKm = DroneSpeedKmH * (TickIntervalSeconds / 3600.0);

            if (tickDistKm >= distKm)
            {
                // Drone reaches (or passes) the waypoint this tick
                drone.CurrentLat = target.Lat;
                drone.CurrentLng = target.Lng;
            }
            else
            {
                // Linear interpolation toward the target
                double ratio = tickDistKm / distKm;
                drone.CurrentLat += (target.Lat - drone.CurrentLat) * ratio;
                drone.CurrentLng += (target.Lng - drone.CurrentLng) * ratio;
            }
        }

        private async Task CompleteMission(AppDbContext context, Drone drone, Mission mission)
        {
            mission.Status = MissionStatus.Completed;
            mission.CompletedAt = DateTime.UtcNow;
            drone.Status = drone.CurrentBatteryPercent < ChargingBatteryThreshold
                ? DroneStatus.Charging
                : DroneStatus.Idle;

            _logger.LogInformation("Mission \"{Name}\" completed by drone {Drone}. Battery: {Battery}%",
                mission.Name, drone.Name, drone.CurrentBatteryPercent);

            // Write final telemetry
            context.TelemetryLogs.Add(new TelemetryLog
            {
                DroneId = drone.Id,
                Timestamp = DateTime.UtcNow,
                Lat = drone.CurrentLat,
                Lng = drone.CurrentLng,
                BatteryPercent = drone.CurrentBatteryPercent
            });

            await context.SaveChangesAsync();
        }

        private async Task AbortMission(AppDbContext context, Drone drone, Mission mission)
        {
            mission.Status = MissionStatus.Aborted;
            mission.CompletedAt = DateTime.UtcNow;
            drone.Status = DroneStatus.Maintenance;

            // Write telemetry entry
            context.TelemetryLogs.Add(new TelemetryLog
            {
                DroneId = drone.Id,
                Timestamp = DateTime.UtcNow,
                Lat = drone.CurrentLat,
                Lng = drone.CurrentLng,
                BatteryPercent = drone.CurrentBatteryPercent
            });

            await context.SaveChangesAsync();
        }
    }
}
