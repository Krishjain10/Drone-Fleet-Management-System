using Microsoft.EntityFrameworkCore;
using DroneFleetOps.Models;
using System.Text.Json;

namespace DroneFleetOps.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Drone> Drones { get; set; } = null!;
        public DbSet<Mission> Missions { get; set; } = null!;
        public DbSet<Waypoint> Waypoints { get; set; } = null!;
        public DbSet<MaintenanceLog> MaintenanceLogs { get; set; } = null!;
        public DbSet<NoFlyZone> NoFlyZones { get; set; } = null!;
        public DbSet<TelemetryLog> TelemetryLogs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ───────────────────────────────────────────────────
            // TPH Inheritance: Drone → DeliveryDrone, SurveyDrone
            // ───────────────────────────────────────────────────
            modelBuilder.Entity<Drone>()
                .HasDiscriminator<string>("DroneDiscriminator")
                .HasValue<DeliveryDrone>("Delivery")
                .HasValue<SurveyDrone>("Survey");

            modelBuilder.Entity<Drone>().ToTable("Drones");

            // ───────────────────────────────────────────────────
            // Indexes for performance
            // ───────────────────────────────────────────────────
            modelBuilder.Entity<TelemetryLog>()
                .HasIndex(t => new { t.DroneId, t.Timestamp })
                .HasDatabaseName("IX_TelemetryLogs_DroneId_Timestamp");

            modelBuilder.Entity<Drone>()
                .HasIndex(d => d.Status)
                .HasDatabaseName("IX_Drones_Status");

            modelBuilder.Entity<Mission>()
                .HasIndex(m => m.Status)
                .HasDatabaseName("IX_Missions_Status");

            modelBuilder.Entity<Mission>()
                .HasIndex(m => m.DroneId)
                .HasDatabaseName("IX_Missions_DroneId");

            modelBuilder.Entity<Waypoint>()
                .HasIndex(w => new { w.MissionId, w.SequenceOrder })
                .HasDatabaseName("IX_Waypoints_MissionId_Sequence");

            modelBuilder.Entity<MaintenanceLog>()
                .HasIndex(m => m.DroneId)
                .HasDatabaseName("IX_MaintenanceLogs_DroneId");

            // ───────────────────────────────────────────────────
            // Relationships
            // ───────────────────────────────────────────────────
            modelBuilder.Entity<Mission>()
                .HasOne(m => m.Drone)
                .WithMany(d => d.Missions)
                .HasForeignKey(m => m.DroneId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Waypoint>()
                .HasOne(w => w.Mission)
                .WithMany(m => m.Waypoints)
                .HasForeignKey(w => w.MissionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MaintenanceLog>()
                .HasOne(ml => ml.Drone)
                .WithMany(d => d.MaintenanceLogs)
                .HasForeignKey(ml => ml.DroneId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TelemetryLog>()
                .HasOne(tl => tl.Drone)
                .WithMany(d => d.TelemetryLogs)
                .HasForeignKey(tl => tl.DroneId)
                .OnDelete(DeleteBehavior.Cascade);

            // ───────────────────────────────────────────────────
            // Seed Data: 10 drones (mixed types)
            // ───────────────────────────────────────────────────
            var seedDate = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);

            // Delivery Drones (6)
            modelBuilder.Entity<DeliveryDrone>().HasData(
                new DeliveryDrone { Id = 1, Name = "Falcon-D1", Type = DroneType.Delivery, BatteryCapacityMinutes = 45, CurrentBatteryPercent = 92, PayloadCapacityKg = 5.0, Status = DroneStatus.Idle, CurrentLat = 28.6139, CurrentLng = 77.2090, FlightHoursTotal = 120, LastMaintenanceDate = seedDate, HasCamera = false, HasLidar = false },
                new DeliveryDrone { Id = 2, Name = "Falcon-D2", Type = DroneType.Delivery, BatteryCapacityMinutes = 60, CurrentBatteryPercent = 78, PayloadCapacityKg = 8.0, Status = DroneStatus.Idle, CurrentLat = 28.6280, CurrentLng = 77.2190, FlightHoursTotal = 85, LastMaintenanceDate = seedDate.AddDays(10), HasCamera = false, HasLidar = false },
                new DeliveryDrone { Id = 3, Name = "Hawk-D3", Type = DroneType.Delivery, BatteryCapacityMinutes = 50, CurrentBatteryPercent = 45, PayloadCapacityKg = 3.0, Status = DroneStatus.Charging, CurrentLat = 28.5355, CurrentLng = 77.2510, FlightHoursTotal = 200, LastMaintenanceDate = seedDate.AddDays(-20), HasCamera = false, HasLidar = false },
                new DeliveryDrone { Id = 4, Name = "Hawk-D4", Type = DroneType.Delivery, BatteryCapacityMinutes = 55, CurrentBatteryPercent = 100, PayloadCapacityKg = 10.0, Status = DroneStatus.Idle, CurrentLat = 28.6508, CurrentLng = 77.2373, FlightHoursTotal = 50, LastMaintenanceDate = seedDate.AddDays(15), HasCamera = false, HasLidar = false },
                new DeliveryDrone { Id = 5, Name = "Eagle-D5", Type = DroneType.Delivery, BatteryCapacityMinutes = 40, CurrentBatteryPercent = 15, PayloadCapacityKg = 4.5, Status = DroneStatus.Maintenance, CurrentLat = 28.5672, CurrentLng = 77.2100, FlightHoursTotal = 310, LastMaintenanceDate = seedDate.AddDays(-45), HasCamera = false, HasLidar = false },
                new DeliveryDrone { Id = 6, Name = "Eagle-D6", Type = DroneType.Delivery, BatteryCapacityMinutes = 65, CurrentBatteryPercent = 88, PayloadCapacityKg = 12.0, Status = DroneStatus.Idle, CurrentLat = 28.6100, CurrentLng = 77.2300, FlightHoursTotal = 75, LastMaintenanceDate = seedDate.AddDays(5), HasCamera = false, HasLidar = false }
            );

            // Survey Drones (4)
            modelBuilder.Entity<SurveyDrone>().HasData(
                new SurveyDrone { Id = 7, Name = "Osprey-S1", Type = DroneType.Survey, BatteryCapacityMinutes = 90, CurrentBatteryPercent = 95, PayloadCapacityKg = 1.0, Status = DroneStatus.Idle, CurrentLat = 28.6353, CurrentLng = 77.2250, FlightHoursTotal = 60, LastMaintenanceDate = seedDate.AddDays(12), HasCamera = true, HasLidar = true },
                new SurveyDrone { Id = 8, Name = "Osprey-S2", Type = DroneType.Survey, BatteryCapacityMinutes = 80, CurrentBatteryPercent = 70, PayloadCapacityKg = 0.5, Status = DroneStatus.Idle, CurrentLat = 28.6200, CurrentLng = 77.2150, FlightHoursTotal = 140, LastMaintenanceDate = seedDate.AddDays(-10), HasCamera = true, HasLidar = false },
                new SurveyDrone { Id = 9, Name = "Kestrel-S3", Type = DroneType.Survey, BatteryCapacityMinutes = 100, CurrentBatteryPercent = 55, PayloadCapacityKg = 1.5, Status = DroneStatus.Charging, CurrentLat = 28.5900, CurrentLng = 77.2400, FlightHoursTotal = 220, LastMaintenanceDate = seedDate.AddDays(-30), HasCamera = true, HasLidar = true },
                new SurveyDrone { Id = 10, Name = "Kestrel-S4", Type = DroneType.Survey, BatteryCapacityMinutes = 75, CurrentBatteryPercent = 82, PayloadCapacityKg = 0.8, Status = DroneStatus.Idle, CurrentLat = 28.6450, CurrentLng = 77.1950, FlightHoursTotal = 30, LastMaintenanceDate = seedDate.AddDays(20), HasCamera = false, HasLidar = true }
            );

            // ───────────────────────────────────────────────────
            // Seed Data: 4 No-Fly Zones (Delhi area landmarks)
            // ───────────────────────────────────────────────────
            modelBuilder.Entity<NoFlyZone>().HasData(
                new NoFlyZone
                {
                    Id = 1,
                    Name = "Parliament House Complex",
                    IsActive = true,
                    PolygonCoordinates = JsonSerializer.Serialize(new[]
                    {
                        new LatLng { Lat = 28.6175, Lng = 77.2075 },
                        new LatLng { Lat = 28.6185, Lng = 77.2120 },
                        new LatLng { Lat = 28.6155, Lng = 77.2130 },
                        new LatLng { Lat = 28.6145, Lng = 77.2085 }
                    })
                },
                new NoFlyZone
                {
                    Id = 2,
                    Name = "IGI Airport Zone",
                    IsActive = true,
                    PolygonCoordinates = JsonSerializer.Serialize(new[]
                    {
                        new LatLng { Lat = 28.5700, Lng = 77.0900 },
                        new LatLng { Lat = 28.5700, Lng = 77.1200 },
                        new LatLng { Lat = 28.5500, Lng = 77.1200 },
                        new LatLng { Lat = 28.5500, Lng = 77.0900 }
                    })
                },
                new NoFlyZone
                {
                    Id = 3,
                    Name = "Rashtrapati Bhavan",
                    IsActive = true,
                    PolygonCoordinates = JsonSerializer.Serialize(new[]
                    {
                        new LatLng { Lat = 28.6145, Lng = 77.1990 },
                        new LatLng { Lat = 28.6165, Lng = 77.2030 },
                        new LatLng { Lat = 28.6130, Lng = 77.2040 },
                        new LatLng { Lat = 28.6110, Lng = 77.2000 }
                    })
                },
                new NoFlyZone
                {
                    Id = 4,
                    Name = "Military Cantonment",
                    IsActive = false,
                    PolygonCoordinates = JsonSerializer.Serialize(new[]
                    {
                        new LatLng { Lat = 28.6000, Lng = 77.1700 },
                        new LatLng { Lat = 28.6050, Lng = 77.1800 },
                        new LatLng { Lat = 28.5950, Lng = 77.1820 },
                        new LatLng { Lat = 28.5900, Lng = 77.1720 }
                    })
                }
            );

            // ───────────────────────────────────────────────────
            // Seed Data: 2 sample completed missions
            // ───────────────────────────────────────────────────
            modelBuilder.Entity<Mission>().HasData(
                new Mission
                {
                    Id = 1,
                    DroneId = 1,
                    Name = "Package Delivery - Connaught Place",
                    Status = MissionStatus.Completed,
                    CreatedAt = seedDate.AddDays(25),
                    StartedAt = seedDate.AddDays(25).AddHours(2),
                    CompletedAt = seedDate.AddDays(25).AddHours(3),
                    TotalDistanceKm = 12.5,
                    RequiredPayloadKg = 2.0,
                    RequiresCamera = false,
                    RequiresLidar = false
                },
                new Mission
                {
                    Id = 2,
                    DroneId = 7,
                    Name = "Terrain Survey - Yamuna Banks",
                    Status = MissionStatus.Completed,
                    CreatedAt = seedDate.AddDays(28),
                    StartedAt = seedDate.AddDays(28).AddHours(1),
                    CompletedAt = seedDate.AddDays(28).AddHours(4),
                    TotalDistanceKm = 25.3,
                    RequiredPayloadKg = 0,
                    RequiresCamera = true,
                    RequiresLidar = true
                },
                new Mission
                {
                    Id = 3,
                    DroneId = null,
                    Name = "Medical Supply Drop - South Delhi",
                    Status = MissionStatus.Pending,
                    CreatedAt = seedDate.AddDays(35),
                    TotalDistanceKm = 0,
                    RequiredPayloadKg = 3.5,
                    RequiresCamera = false,
                    RequiresLidar = false
                }
            );

            // Waypoints for completed missions
            modelBuilder.Entity<Waypoint>().HasData(
                // Mission 1 waypoints
                new Waypoint { Id = 1, MissionId = 1, SequenceOrder = 1, Lat = 28.6139, Lng = 77.2090, IsDeliveryPoint = false },
                new Waypoint { Id = 2, MissionId = 1, SequenceOrder = 2, Lat = 28.6250, Lng = 77.2200, IsDeliveryPoint = false },
                new Waypoint { Id = 3, MissionId = 1, SequenceOrder = 3, Lat = 28.6340, Lng = 77.2190, IsDeliveryPoint = true },
                new Waypoint { Id = 4, MissionId = 1, SequenceOrder = 4, Lat = 28.6320, Lng = 77.2170, IsDeliveryPoint = false },

                // Mission 2 waypoints
                new Waypoint { Id = 5, MissionId = 2, SequenceOrder = 1, Lat = 28.6353, Lng = 77.2250, IsDeliveryPoint = false },
                new Waypoint { Id = 6, MissionId = 2, SequenceOrder = 2, Lat = 28.6400, Lng = 77.2450, IsDeliveryPoint = false },
                new Waypoint { Id = 7, MissionId = 2, SequenceOrder = 3, Lat = 28.6550, Lng = 77.2500, IsDeliveryPoint = false },
                new Waypoint { Id = 8, MissionId = 2, SequenceOrder = 4, Lat = 28.6600, Lng = 77.2350, IsDeliveryPoint = false },
                new Waypoint { Id = 9, MissionId = 2, SequenceOrder = 5, Lat = 28.6500, Lng = 77.2300, IsDeliveryPoint = false },

                // Mission 3 waypoints (pending mission)
                new Waypoint { Id = 10, MissionId = 3, SequenceOrder = 1, Lat = 28.5500, Lng = 77.2200, IsDeliveryPoint = false },
                new Waypoint { Id = 11, MissionId = 3, SequenceOrder = 2, Lat = 28.5400, Lng = 77.2300, IsDeliveryPoint = true },
                new Waypoint { Id = 12, MissionId = 3, SequenceOrder = 3, Lat = 28.5350, Lng = 77.2250, IsDeliveryPoint = false }
            );

            // ───────────────────────────────────────────────────
            // Seed Data: Maintenance logs
            // ───────────────────────────────────────────────────
            modelBuilder.Entity<MaintenanceLog>().HasData(
                new MaintenanceLog { Id = 1, DroneId = 1, ScheduledDate = seedDate, CompletedDate = seedDate, Reason = "Routine inspection — 100-hour check", Status = MaintenanceStatus.Completed },
                new MaintenanceLog { Id = 2, DroneId = 5, ScheduledDate = seedDate.AddDays(-10), Reason = "Battery cell replacement — degraded capacity", Status = MaintenanceStatus.Scheduled },
                new MaintenanceLog { Id = 3, DroneId = 3, ScheduledDate = seedDate.AddDays(-5), CompletedDate = seedDate.AddDays(-4), Reason = "Motor calibration after hard landing", Status = MaintenanceStatus.Completed },
                new MaintenanceLog { Id = 4, DroneId = 9, ScheduledDate = seedDate.AddDays(5), Reason = "LiDAR sensor recalibration", Status = MaintenanceStatus.Scheduled }
            );
        }
    }
}
