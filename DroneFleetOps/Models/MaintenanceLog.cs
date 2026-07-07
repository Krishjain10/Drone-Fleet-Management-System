using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DroneFleetOps.Models
{
    public class MaintenanceLog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int DroneId { get; set; }

        [ForeignKey("DroneId")]
        public virtual Drone? Drone { get; set; }

        [Required]
        [Display(Name = "Scheduled Date")]
        [DataType(DataType.Date)]
        public DateTime ScheduledDate { get; set; }

        [Display(Name = "Completed Date")]
        [DataType(DataType.Date)]
        public DateTime? CompletedDate { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        [Required]
        public MaintenanceStatus Status { get; set; } = MaintenanceStatus.Scheduled;
    }
}
