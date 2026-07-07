using Microsoft.AspNetCore.Mvc;
using DroneFleetOps.Models;
using DroneFleetOps.Models.ViewModels;
using DroneFleetOps.Services;
using System.Text.Json;

namespace DroneFleetOps.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IDroneService _droneService;
        private readonly IMissionService _missionService;
        private readonly INoFlyZoneService _noFlyZoneService;

        public DashboardController(
            IDroneService droneService,
            IMissionService missionService,
            INoFlyZoneService noFlyZoneService)
        {
            _droneService = droneService;
            _missionService = missionService;
            _noFlyZoneService = noFlyZoneService;
        }

        public async Task<IActionResult> Index()
        {
            var model = await BuildDashboardModel();
            return View(model);
        }

        /// <summary>
        /// API endpoint for live dashboard polling. Called every 3 seconds by the frontend.
        /// </summary>
        [HttpGet]
        [Route("api/dashboard/live")]
        public async Task<IActionResult> GetLiveData()
        {
            var model = await BuildDashboardModel();
            return Json(model);
        }

        private async Task<DashboardViewModel> BuildDashboardModel()
        {
            var drones = await _droneService.GetAllDronesAsync();
            var activeMissions = await _missionService.GetActiveMissionsAsync();
            var noFlyZones = await _noFlyZoneService.GetActiveAsync();

            var model = new DashboardViewModel
            {
                TotalDrones = drones.Count,
                IdleDrones = drones.Count(d => d.Status == DroneStatus.Idle),
                InFlightDrones = drones.Count(d => d.Status == DroneStatus.InFlight),
                ChargingDrones = drones.Count(d => d.Status == DroneStatus.Charging),
                MaintenanceDrones = drones.Count(d => d.Status == DroneStatus.Maintenance),
                DronePositions = drones.Select(d => new DroneMapItem
                {
                    Id = d.Id,
                    Name = d.Name,
                    Type = d.Type.ToString(),
                    Status = d.Status.ToString(),
                    Lat = d.CurrentLat,
                    Lng = d.CurrentLng,
                    BatteryPercent = d.CurrentBatteryPercent,
                    CurrentMission = d.Missions?
                        .FirstOrDefault(m => m.Status == MissionStatus.InProgress)?.Name
                }).ToList(),
                ActiveMissions = activeMissions.Select(m =>
                {
                    int totalWaypoints = m.Waypoints?.Count ?? 0;
                    int completedWaypoints = 0;

                    // Estimate progress based on drone's current position vs waypoints
                    if (m.Drone != null && m.Waypoints != null && totalWaypoints > 0)
                    {
                        var orderedWps = m.Waypoints.OrderBy(w => w.SequenceOrder).ToList();
                        for (int i = 0; i < orderedWps.Count; i++)
                        {
                            double dist = HaversineQuick(
                                m.Drone.CurrentLat, m.Drone.CurrentLng,
                                orderedWps[i].Lat, orderedWps[i].Lng);
                            if (dist < 0.05) // within 50m
                            {
                                completedWaypoints = i + 1;
                            }
                            else
                            {
                                break;
                            }
                        }
                    }

                    double progress = m.Status == MissionStatus.Completed ? 100 :
                                     totalWaypoints > 0 ? (completedWaypoints * 100.0 / totalWaypoints) : 0;

                    return new ActiveMissionItem
                    {
                        Id = m.Id,
                        Name = m.Name,
                        DroneName = m.Drone?.Name ?? "Unassigned",
                        Status = m.Status.ToString(),
                        ProgressPercent = Math.Round(progress, 1),
                        TotalDistanceKm = m.TotalDistanceKm,
                        CompletedWaypoints = completedWaypoints,
                        TotalWaypoints = totalWaypoints
                    };
                }).ToList(),
                NoFlyZones = noFlyZones.Select(z =>
                {
                    var coords = JsonSerializer.Deserialize<List<LatLng>>(z.PolygonCoordinates);
                    return new NoFlyZoneMapItem
                    {
                        Id = z.Id,
                        Name = z.Name,
                        Coordinates = coords?.Select(c => new double[] { c.Lat, c.Lng }).ToList()
                                      ?? new List<double[]>()
                    };
                }).ToList()
            };

            return model;
        }

        private static double HaversineQuick(double lat1, double lng1, double lat2, double lng2)
        {
            const double R = 6371.0;
            double dLat = (lat2 - lat1) * Math.PI / 180;
            double dLng = (lng2 - lng1) * Math.PI / 180;
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                       Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
            return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        }
    }
}
