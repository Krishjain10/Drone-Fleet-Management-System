using System.ComponentModel.DataAnnotations;

namespace DroneFleetOps.Models
{
    public class NoFlyZone
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// JSON array of lat/lng coordinate pairs defining the polygon boundary.
        /// Format: [{"lat": 28.61, "lng": 77.20}, {"lat": 28.62, "lng": 77.21}, ...]
        /// Minimum 3 points required to form a polygon.
        /// </summary>
        [Required]
        public string PolygonCoordinates { get; set; } = "[]";

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;
    }

    /// <summary>
    /// Helper class for deserializing polygon coordinate points from JSON.
    /// </summary>
    public class LatLng
    {
        public double Lat { get; set; }
        public double Lng { get; set; }
    }
}
