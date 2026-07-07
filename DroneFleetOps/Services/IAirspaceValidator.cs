using DroneFleetOps.Models;
using DroneFleetOps.Models.ViewModels;

namespace DroneFleetOps.Services
{
    public interface IAirspaceValidator
    {
        /// <summary>
        /// Validates a route against all active no-fly zones.
        /// Returns validation results with any violations found.
        /// </summary>
        Task<RouteValidationResult> ValidateRouteAsync(List<WaypointInput> waypoints);

        /// <summary>
        /// Point-in-polygon test using the ray casting algorithm.
        /// </summary>
        bool IsPointInPolygon(double lat, double lng, List<LatLng> polygon);
    }
}
