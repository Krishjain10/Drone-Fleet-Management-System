using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DroneFleetOps.Models
{
    public class Waypoint
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MissionId { get; set; }

        [ForeignKey("MissionId")]
        public virtual Mission? Mission { get; set; }

        [Required]
        [Display(Name = "Sequence")]
        public int SequenceOrder { get; set; }

        [Required]
        [Range(-90, 90)]
        public double Lat { get; set; }

        [Required]
        [Range(-180, 180)]
        public double Lng { get; set; }

        [Display(Name = "Delivery Point")]
        public bool IsDeliveryPoint { get; set; }
    }
}
