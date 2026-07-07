using System.Text.Json;
using DroneFleetOps.Models;
using DroneFleetOps.Models.ViewModels;
using DroneFleetOps.Data.Repositories;

namespace DroneFleetOps.Services
{
    /// <summary>
    /// Validates flight routes against active no-fly zones using:
    /// 1. Ray casting (point-in-polygon) — checks if any waypoint falls inside a restricted zone
    /// 2. Segment-polygon edge intersection — checks if any route segment crosses a zone boundary
    /// </summary>
    public class AirspaceValidator : IAirspaceValidator
    {
        private readonly INoFlyZoneRepository _noFlyZoneRepo;

        public AirspaceValidator(INoFlyZoneRepository noFlyZoneRepo)
        {
            _noFlyZoneRepo = noFlyZoneRepo;
        }

        public async Task<RouteValidationResult> ValidateRouteAsync(List<WaypointInput> waypoints)
        {
            var result = new RouteValidationResult { IsValid = true };
            var activeZones = await _noFlyZoneRepo.GetActiveAsync();

            foreach (var zone in activeZones)
            {
                var polygon = JsonSerializer.Deserialize<List<LatLng>>(zone.PolygonCoordinates);
                if (polygon == null || polygon.Count < 3) continue;

                // Check 1: Is any waypoint inside this no-fly zone?
                for (int i = 0; i < waypoints.Count; i++)
                {
                    if (IsPointInPolygon(waypoints[i].Lat, waypoints[i].Lng, polygon))
                    {
                        result.IsValid = false;
                        result.Errors.Add(
                            $"Waypoint {i + 1} ({waypoints[i].Lat:F4}, {waypoints[i].Lng:F4}) " +
                            $"is inside no-fly zone \"{zone.Name}\"");
                    }
                }

                // Check 2: Does any route segment cross a no-fly zone boundary?
                for (int i = 0; i < waypoints.Count - 1; i++)
                {
                    if (DoesSegmentIntersectPolygon(
                        waypoints[i].Lat, waypoints[i].Lng,
                        waypoints[i + 1].Lat, waypoints[i + 1].Lng,
                        polygon))
                    {
                        result.IsValid = false;
                        result.Warnings.Add(
                            $"Route segment {i + 1}→{i + 2} crosses no-fly zone \"{zone.Name}\"");
                    }
                }
            }

            if (result.IsValid)
            {
                result.Warnings.Add("Route cleared — no airspace conflicts detected");
            }

            return result;
        }

        /// <summary>
        /// Ray Casting Algorithm (point-in-polygon test):
        /// Cast a horizontal ray from the point to the right (positive x direction).
        /// Count how many polygon edges the ray crosses.
        /// If odd → point is inside; if even → point is outside.
        /// 
        /// Time complexity: O(n) where n is the number of polygon vertices.
        /// 
        /// This works because a ray from inside a simple polygon must cross an odd
        /// number of edges to escape, while a ray from outside crosses an even number.
        /// </summary>
        public bool IsPointInPolygon(double lat, double lng, List<LatLng> polygon)
        {
            bool inside = false;
            int n = polygon.Count;

            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                double yi = polygon[i].Lat, xi = polygon[i].Lng;
                double yj = polygon[j].Lat, xj = polygon[j].Lng;

                // Check if the ray crosses edge (i, j)
                if ((yi > lat) != (yj > lat) &&
                    lng < (xj - xi) * (lat - yi) / (yj - yi) + xi)
                {
                    inside = !inside;
                }
            }

            return inside;
        }

        /// <summary>
        /// Tests whether a line segment intersects any edge of a polygon.
        /// Uses the cross-product orientation method for segment-segment intersection.
        /// </summary>
        private bool DoesSegmentIntersectPolygon(
            double lat1, double lng1, double lat2, double lng2,
            List<LatLng> polygon)
        {
            int n = polygon.Count;
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                if (DoSegmentsIntersect(
                    lat1, lng1, lat2, lng2,
                    polygon[i].Lat, polygon[i].Lng,
                    polygon[j].Lat, polygon[j].Lng))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Determines if two line segments (p1-p2) and (p3-p4) intersect using cross products.
        /// Uses the orientation-based approach (Shamos-Hoey):
        /// Two segments intersect if and only if:
        ///   - p1 and p2 are on opposite sides of the line through p3-p4, AND
        ///   - p3 and p4 are on opposite sides of the line through p1-p2
        /// </summary>
        private bool DoSegmentsIntersect(
            double p1Lat, double p1Lng, double p2Lat, double p2Lng,
            double p3Lat, double p3Lng, double p4Lat, double p4Lng)
        {
            double d1 = CrossProduct(p3Lat, p3Lng, p4Lat, p4Lng, p1Lat, p1Lng);
            double d2 = CrossProduct(p3Lat, p3Lng, p4Lat, p4Lng, p2Lat, p2Lng);
            double d3 = CrossProduct(p1Lat, p1Lng, p2Lat, p2Lng, p3Lat, p3Lng);
            double d4 = CrossProduct(p1Lat, p1Lng, p2Lat, p2Lng, p4Lat, p4Lng);

            if (((d1 > 0 && d2 < 0) || (d1 < 0 && d2 > 0)) &&
                ((d3 > 0 && d4 < 0) || (d3 < 0 && d4 > 0)))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Cross product of vectors (b-a) and (c-a).
        /// Positive = c is counter-clockwise from ab
        /// Negative = c is clockwise from ab
        /// Zero = collinear
        /// </summary>
        private double CrossProduct(double aLat, double aLng, double bLat, double bLng, double cLat, double cLng)
        {
            return (bLat - aLat) * (cLng - aLng) - (bLng - aLng) * (cLat - aLat);
        }
    }
}
