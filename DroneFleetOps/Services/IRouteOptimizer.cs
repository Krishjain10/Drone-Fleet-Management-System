using DroneFleetOps.Models;
using DroneFleetOps.Models.ViewModels;

namespace DroneFleetOps.Services
{
    public interface IRouteOptimizer
    {
        /// <summary>
        /// Optimizes a set of waypoints using nearest-neighbor heuristic + 2-opt improvement.
        /// Returns the optimized order and total distance in km.
        /// </summary>
        (List<WaypointInput> OptimizedRoute, double TotalDistanceKm) OptimizeRoute(List<WaypointInput> waypoints);

        /// <summary>
        /// Calculates the Haversine distance between two lat/lng points in kilometers.
        /// </summary>
        double HaversineDistanceKm(double lat1, double lng1, double lat2, double lng2);
    }
}
