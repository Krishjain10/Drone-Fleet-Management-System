using DroneFleetOps.Models;
using DroneFleetOps.Models.ViewModels;
using DroneFleetOps.Data.Repositories;

namespace DroneFleetOps.Services
{
    public class MissionService : IMissionService
    {
        private readonly IMissionRepository _missionRepo;
        private readonly IWaypointRepository _waypointRepo;
        private readonly IDroneRepository _droneRepo;
        private readonly IRouteOptimizer _routeOptimizer;
        private readonly IAirspaceValidator _airspaceValidator;
        private readonly IDroneService _droneService;

        public MissionService(
            IMissionRepository missionRepo,
            IWaypointRepository waypointRepo,
            IDroneRepository droneRepo,
            IRouteOptimizer routeOptimizer,
            IAirspaceValidator airspaceValidator,
            IDroneService droneService)
        {
            _missionRepo = missionRepo;
            _waypointRepo = waypointRepo;
            _droneRepo = droneRepo;
            _routeOptimizer = routeOptimizer;
            _airspaceValidator = airspaceValidator;
            _droneService = droneService;
        }

        public async Task<List<Mission>> GetAllMissionsAsync()
        {
            return await _missionRepo.GetAllAsync();
        }

        public async Task<List<Mission>> GetActiveMissionsAsync()
        {
            return await _missionRepo.GetActiveMissionsAsync();
        }

        public async Task<Mission?> GetMissionByIdAsync(int id)
        {
            return await _missionRepo.GetByIdAsync(id);
        }

        public async Task<Mission?> GetMissionWithWaypointsAsync(int id)
        {
            return await _missionRepo.GetByIdWithWaypointsAsync(id);
        }

        /// <summary>
        /// Mission creation workflow:
        /// 1. Optimize waypoint route (nearest-neighbor + 2-opt)
        /// 2. Validate route against no-fly zones
        /// 3. Auto-assign or manually assign a drone
        /// 4. Persist the mission with optimized waypoints
        /// </summary>
        public async Task<(Mission Mission, RouteValidationResult Validation)> CreateMissionAsync(MissionCreateViewModel model)
        {
            // Step 1: Optimize the route
            var (optimizedRoute, totalDistance) = _routeOptimizer.OptimizeRoute(model.Waypoints);

            // Step 2: Validate against no-fly zones
            var validation = await _airspaceValidator.ValidateRouteAsync(optimizedRoute);
            validation.TotalDistanceKm = totalDistance;
            validation.OptimizedWaypoints = optimizedRoute;

            // Create the mission entity
            var mission = new Mission
            {
                Name = model.Name,
                Status = MissionStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                TotalDistanceKm = totalDistance,
                RequiredPayloadKg = model.RequiredPayloadKg,
                RequiresCamera = model.RequiresCamera,
                RequiresLidar = model.RequiresLidar
            };

            // Step 3: Assign drone
            if (model.AutoAssign)
            {
                var bestDrone = await _droneService.FindBestDroneForMissionAsync(mission);
                if (bestDrone != null)
                {
                    mission.DroneId = bestDrone.Id;
                    mission.Status = MissionStatus.Assigned;
                }
            }
            else if (model.DroneId.HasValue)
            {
                var drone = await _droneRepo.GetByIdAsync(model.DroneId.Value);
                if (drone != null && drone.IsSuitableForMission(mission))
                {
                    mission.DroneId = model.DroneId.Value;
                    mission.Status = MissionStatus.Assigned;
                }
            }

            // Step 4: Persist mission
            await _missionRepo.AddAsync(mission);

            // Add optimized waypoints
            var waypoints = optimizedRoute.Select((wp, index) => new Waypoint
            {
                MissionId = mission.Id,
                SequenceOrder = index + 1,
                Lat = wp.Lat,
                Lng = wp.Lng,
                IsDeliveryPoint = wp.IsDeliveryPoint
            }).ToList();

            await _waypointRepo.AddRangeAsync(waypoints);

            return (mission, validation);
        }

        public async Task StartMissionAsync(int missionId)
        {
            var mission = await _missionRepo.GetByIdAsync(missionId);
            if (mission == null || mission.DroneId == null) return;
            if (mission.Status != MissionStatus.Assigned) return;

            mission.Status = MissionStatus.InProgress;
            mission.StartedAt = DateTime.UtcNow;
            await _missionRepo.UpdateAsync(mission);

            var drone = await _droneRepo.GetByIdAsync(mission.DroneId.Value);
            if (drone != null)
            {
                drone.Status = DroneStatus.InFlight;
                await _droneRepo.UpdateAsync(drone);
            }
        }

        public async Task CompleteMissionAsync(int missionId)
        {
            var mission = await _missionRepo.GetByIdAsync(missionId);
            if (mission == null) return;

            mission.Status = MissionStatus.Completed;
            mission.CompletedAt = DateTime.UtcNow;
            await _missionRepo.UpdateAsync(mission);

            if (mission.DroneId.HasValue)
            {
                var drone = await _droneRepo.GetByIdAsync(mission.DroneId.Value);
                if (drone != null)
                {
                    drone.Status = drone.CurrentBatteryPercent < 20 ? DroneStatus.Charging : DroneStatus.Idle;
                    await _droneRepo.UpdateAsync(drone);
                }
            }
        }

        public async Task AbortMissionAsync(int missionId)
        {
            var mission = await _missionRepo.GetByIdAsync(missionId);
            if (mission == null) return;

            mission.Status = MissionStatus.Aborted;
            mission.CompletedAt = DateTime.UtcNow;
            await _missionRepo.UpdateAsync(mission);

            if (mission.DroneId.HasValue)
            {
                var drone = await _droneRepo.GetByIdAsync(mission.DroneId.Value);
                if (drone != null)
                {
                    drone.Status = DroneStatus.Maintenance;
                    await _droneRepo.UpdateAsync(drone);
                }
            }
        }
    }
}
