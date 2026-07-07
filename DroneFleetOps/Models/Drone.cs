using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DroneFleetOps.Models
{
    /// <summary>
    /// Abstract base class for all drone types.
    /// Uses TPH (Table-Per-Hierarchy) inheritance with EF Core — a discriminator column "Type"
    /// differentiates DeliveryDrone from SurveyDrone in the same "Drones" table.
    /// </summary>
    public abstract class Drone
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Drone Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        public DroneType Type { get; set; }

        [Required]
        [Range(1, 600)]
        [Display(Name = "Battery Capacity (min)")]
        public int BatteryCapacityMinutes { get; set; }

        [Required]
        [Range(0, 100)]
        [Display(Name = "Current Battery %")]
        public double CurrentBatteryPercent { get; set; } = 100.0;

        [Range(0, 100)]
        [Display(Name = "Payload Capacity (kg)")]
        public double PayloadCapacityKg { get; set; }

        [Required]
        public DroneStatus Status { get; set; } = DroneStatus.Idle;

        [Display(Name = "Current Latitude")]
        public double CurrentLat { get; set; }

        [Display(Name = "Current Longitude")]
        public double CurrentLng { get; set; }

        [Range(0, double.MaxValue)]
        [Display(Name = "Total Flight Hours")]
        public double FlightHoursTotal { get; set; }

        [Display(Name = "Last Maintenance")]
        [DataType(DataType.Date)]
        public DateTime LastMaintenanceDate { get; set; } = DateTime.UtcNow;

        // Sensor capabilities (used by SurveyDrone suitability checks)
        [Display(Name = "Has Camera")]
        public bool HasCamera { get; set; }

        [Display(Name = "Has LiDAR")]
        public bool HasLidar { get; set; }

        // Navigation properties
        public virtual ICollection<Mission> Missions { get; set; } = new List<Mission>();
        public virtual ICollection<MaintenanceLog> MaintenanceLogs { get; set; } = new List<MaintenanceLog>();
        public virtual ICollection<TelemetryLog> TelemetryLogs { get; set; } = new List<TelemetryLog>();

        /// <summary>
        /// Polymorphic method: each drone type implements its own logic
        /// to determine if it can handle a given mission.
        /// </summary>
        public abstract bool IsSuitableForMission(Mission mission);

        /// <summary>
        /// Returns a human-readable summary of why this drone is or isn't suitable.
        /// </summary>
        public abstract string GetSuitabilityReason(Mission mission);
    }
}
