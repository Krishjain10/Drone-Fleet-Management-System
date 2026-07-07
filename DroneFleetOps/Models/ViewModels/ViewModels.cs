namespace DroneFleetOps.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalDrones { get; set; }
        public int IdleDrones { get; set; }
        public int InFlightDrones { get; set; }
        public int ChargingDrones { get; set; }
        public int MaintenanceDrones { get; set; }
        public List<DroneMapItem> DronePositions { get; set; } = new();
        public List<ActiveMissionItem> ActiveMissions { get; set; } = new();
        public List<NoFlyZoneMapItem> NoFlyZones { get; set; } = new();
    }

    public class DroneMapItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public double Lat { get; set; }
        public double Lng { get; set; }
        public double BatteryPercent { get; set; }
        public string? CurrentMission { get; set; }
    }

    public class ActiveMissionItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DroneName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public double ProgressPercent { get; set; }
        public double TotalDistanceKm { get; set; }
        public int CompletedWaypoints { get; set; }
        public int TotalWaypoints { get; set; }
    }

    public class NoFlyZoneMapItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<double[]> Coordinates { get; set; } = new();
    }

    public class MissionCreateViewModel
    {
        public string Name { get; set; } = string.Empty;
        public int? DroneId { get; set; }
        public double RequiredPayloadKg { get; set; }
        public bool RequiresCamera { get; set; }
        public bool RequiresLidar { get; set; }
        public List<WaypointInput> Waypoints { get; set; } = new();
        public List<Drone> AvailableDrones { get; set; } = new();
        public bool AutoAssign { get; set; } = true;
    }

    public class WaypointInput
    {
        public double Lat { get; set; }
        public double Lng { get; set; }
        public bool IsDeliveryPoint { get; set; }
    }

    public class DroneDetailViewModel
    {
        public Drone Drone { get; set; } = null!;
        public List<Mission> MissionHistory { get; set; } = new();
        public List<MaintenanceLog> MaintenanceHistory { get; set; } = new();
        public List<TelemetryLog> RecentTelemetry { get; set; } = new();
    }

    public class MaintenanceDashboardItem
    {
        public int DroneId { get; set; }
        public string DroneName { get; set; } = string.Empty;
        public string DroneType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public double BatteryPercent { get; set; }
        public double FlightHoursTotal { get; set; }
        public DateTime LastMaintenanceDate { get; set; }
        public double UrgencyScore { get; set; }
        public string UrgencyLevel { get; set; } = string.Empty;
    }

    public class RouteValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Warnings { get; set; } = new();
        public List<string> Errors { get; set; } = new();
        public double TotalDistanceKm { get; set; }
        public List<WaypointInput> OptimizedWaypoints { get; set; } = new();
    }
}
