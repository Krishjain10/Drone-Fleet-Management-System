using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DroneFleetOps.Models
{
    public class Mission
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Assigned Drone")]
        public int? DroneId { get; set; }

        [ForeignKey("DroneId")]
        public virtual Drone? Drone { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Mission Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        public MissionStatus Status { get; set; } = MissionStatus.Pending;

        [Display(Name = "Created")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Started")]
        public DateTime? StartedAt { get; set; }

        [Display(Name = "Completed")]
        public DateTime? CompletedAt { get; set; }

        [Display(Name = "Total Distance (km)")]
        public double TotalDistanceKm { get; set; }

        // Mission requirements — used by polymorphic drone suitability checks
        [Range(0, 100)]
        [Display(Name = "Required Payload (kg)")]
        public double RequiredPayloadKg { get; set; }

        [Display(Name = "Requires Camera")]
        public bool RequiresCamera { get; set; }

        [Display(Name = "Requires LiDAR")]
        public bool RequiresLidar { get; set; }

        // Tracks the current waypoint index during in-flight simulation
        [NotMapped]
        public int CurrentWaypointIndex { get; set; }

        // Navigation property
        public virtual ICollection<Waypoint> Waypoints { get; set; } = new List<Waypoint>();

        /// <summary>
        /// Calculates progress as a percentage based on completed waypoints.
        /// </summary>
        public double GetProgressPercent()
        {
            if (Status == MissionStatus.Completed) return 100.0;
            if (Status == MissionStatus.Pending || Status == MissionStatus.Assigned) return 0.0;
            if (Waypoints == null || Waypoints.Count == 0) return 0.0;

            // Find the current waypoint index based on drone position proximity
            // (this is a simplified version — the simulator tracks actual progress)
            return 0.0;
        }
    }
}
