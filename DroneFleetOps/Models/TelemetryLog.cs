using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DroneFleetOps.Models
{
    public class TelemetryLog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int DroneId { get; set; }

        [ForeignKey("DroneId")]
        public virtual Drone? Drone { get; set; }

        [Required]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [Required]
        public double Lat { get; set; }

        [Required]
        public double Lng { get; set; }

        [Required]
        [Range(0, 100)]
        public double BatteryPercent { get; set; }
    }
}
