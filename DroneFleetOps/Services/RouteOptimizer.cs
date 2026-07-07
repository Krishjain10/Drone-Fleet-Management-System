using DroneFleetOps.Models.ViewModels;

namespace DroneFleetOps.Services
{
    /// <summary>
    /// Route optimizer using a two-phase approach to approximate the Travelling Salesman Problem (TSP):
    /// 
    /// Phase 1 — Nearest-Neighbor Heuristic: O(n²)
    ///   Starting from the first waypoint, greedily select the closest unvisited waypoint.
    ///   This produces a reasonable initial tour, typically within 25% of optimal for geographic coordinates.
    /// 
    /// Phase 2 — 2-Opt Improvement: O(n²) per pass, runs until no improvement
    ///   Iteratively reverses sub-segments of the tour. For each pair (i, j), checks if reversing
    ///   the segment between them reduces total distance. This is a standard local-search improvement
    ///   that eliminates crossing edges.
    ///
    /// Combined complexity: O(n² × k) where k is the number of 2-opt passes (typically small, ~5-20).
    /// For the typical mission with &lt;50 waypoints, this runs in under 1ms.
    /// </summary>
    public class RouteOptimizer : IRouteOptimizer
    {
        private const double EarthRadiusKm = 6371.0;
        private const int Max2OptPasses = 100;

        public (List<WaypointInput> OptimizedRoute, double TotalDistanceKm) OptimizeRoute(List<WaypointInput> waypoints)
        {
            if (waypoints == null || waypoints.Count <= 2)
            {
                double simpleDist = CalculateTotalDistance(waypoints ?? new List<WaypointInput>());
                return (waypoints ?? new List<WaypointInput>(), simpleDist);
            }

            // Phase 1: Nearest-neighbor heuristic — O(n²)
            var route = NearestNeighborRoute(waypoints);

            // Phase 2: 2-opt improvement — iterative O(n²) per pass
            route = TwoOptImprove(route);

            double totalDistance = CalculateTotalDistance(route);
            return (route, totalDistance);
        }

        /// <summary>
        /// Nearest-neighbor heuristic: start from the first waypoint, always pick the closest unvisited next.
        /// Time complexity: O(n²) — for each of n waypoints, scan remaining O(n) candidates.
        /// </summary>
        private List<WaypointInput> NearestNeighborRoute(List<WaypointInput> waypoints)
        {
            var remaining = new List<WaypointInput>(waypoints);
            var route = new List<WaypointInput>();

            // Start from the first waypoint
            var current = remaining[0];
            route.Add(current);
            remaining.RemoveAt(0);

            while (remaining.Count > 0)
            {
                double minDist = double.MaxValue;
                int nearestIdx = 0;

                for (int i = 0; i < remaining.Count; i++)
                {
                    double dist = HaversineDistanceKm(current.Lat, current.Lng, remaining[i].Lat, remaining[i].Lng);
                    if (dist < minDist)
                    {
                        minDist = dist;
                        nearestIdx = i;
                    }
                }

                current = remaining[nearestIdx];
                route.Add(current);
                remaining.RemoveAt(nearestIdx);
            }

            return route;
        }

        /// <summary>
        /// 2-opt improvement: iteratively reverse sub-segments to eliminate crossing edges.
        /// For each pair (i, j), check if reversing route[i+1..j] reduces total distance.
        /// Time complexity: O(n²) per pass. Runs until no improvement or max iterations.
        ///
        /// The key insight: if edges (i→i+1) and (j→j+1) cross, reversing the segment between
        /// them creates edges (i→j) and (i+1→j+1), which are shorter by the triangle inequality.
        /// </summary>
        private List<WaypointInput> TwoOptImprove(List<WaypointInput> route)
        {
            bool improved = true;
            int passes = 0;

            while (improved && passes < Max2OptPasses)
            {
                improved = false;
                passes++;

                for (int i = 0; i < route.Count - 2; i++)
                {
                    for (int j = i + 2; j < route.Count; j++)
                    {
                        // Calculate distance change if we reverse route[i+1..j]
                        double d1 = HaversineDistanceKm(route[i].Lat, route[i].Lng, route[i + 1].Lat, route[i + 1].Lng);
                        double d2 = j + 1 < route.Count
                            ? HaversineDistanceKm(route[j].Lat, route[j].Lng, route[j + 1].Lat, route[j + 1].Lng)
                            : 0;

                        double d3 = HaversineDistanceKm(route[i].Lat, route[i].Lng, route[j].Lat, route[j].Lng);
                        double d4 = j + 1 < route.Count
                            ? HaversineDistanceKm(route[i + 1].Lat, route[i + 1].Lng, route[j + 1].Lat, route[j + 1].Lng)
                            : 0;

                        // If reversing the segment reduces total distance, do it
                        if (d1 + d2 > d3 + d4)
                        {
                            // Reverse the sub-segment route[i+1..j]
                            route.Reverse(i + 1, j - i);
                            improved = true;
                        }
                    }
                }
            }

            return route;
        }

        /// <summary>
        /// Haversine formula: calculates the great-circle distance between two points on Earth.
        /// Accurate to ~0.5% for typical drone mission distances (up to ~100km).
        /// </summary>
        public double HaversineDistanceKm(double lat1, double lng1, double lat2, double lng2)
        {
            double dLat = DegreesToRadians(lat2 - lat1);
            double dLng = DegreesToRadians(lng2 - lng1);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                       Math.Sin(dLng / 2) * Math.Sin(dLng / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return EarthRadiusKm * c;
        }

        private double CalculateTotalDistance(List<WaypointInput> route)
        {
            double total = 0;
            for (int i = 0; i < route.Count - 1; i++)
            {
                total += HaversineDistanceKm(route[i].Lat, route[i].Lng, route[i + 1].Lat, route[i + 1].Lng);
            }
            return Math.Round(total, 2);
        }

        private static double DegreesToRadians(double degrees)
        {
            return degrees * Math.PI / 180.0;
        }
    }
}
