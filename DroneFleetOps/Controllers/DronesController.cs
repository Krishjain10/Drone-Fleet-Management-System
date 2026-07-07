using Microsoft.AspNetCore.Mvc;
using DroneFleetOps.Models;
using DroneFleetOps.Models.ViewModels;
using DroneFleetOps.Services;
using DroneFleetOps.Data.Repositories;

namespace DroneFleetOps.Controllers
{
    public class DronesController : Controller
    {
        private readonly IDroneService _droneService;
        private readonly IMaintenanceRepository _maintenanceRepo;
        private readonly ITelemetryRepository _telemetryRepo;

        public DronesController(
            IDroneService droneService,
            IMaintenanceRepository maintenanceRepo,
            ITelemetryRepository telemetryRepo)
        {
            _droneService = droneService;
            _maintenanceRepo = maintenanceRepo;
            _telemetryRepo = telemetryRepo;
        }

        // GET: /Drones
        public async Task<IActionResult> Index(DroneStatus? status, DroneType? type)
        {
            var drones = await _droneService.GetAllDronesAsync(status, type);
            ViewBag.StatusFilter = status;
            ViewBag.TypeFilter = type;
            return View(drones);
        }

        // GET: /Drones/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var drone = await _droneService.GetDroneWithDetailsAsync(id);
            if (drone == null) return NotFound();

            var telemetry = await _telemetryRepo.GetRecentByDroneIdAsync(id, 20);

            var model = new DroneDetailViewModel
            {
                Drone = drone,
                MissionHistory = drone.Missions?.ToList() ?? new List<Mission>(),
                MaintenanceHistory = drone.MaintenanceLogs?.ToList() ?? new List<MaintenanceLog>(),
                RecentTelemetry = telemetry
            };

            return View(model);
        }

        // GET: /Drones/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Drones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string name, DroneType type, int batteryCapacityMinutes,
            double payloadCapacityKg, double currentLat, double currentLng, bool hasCamera, bool hasLidar)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                ModelState.AddModelError("", "Name is required");
                return View();
            }

            Drone drone = type == DroneType.Delivery
                ? new DeliveryDrone()
                : new SurveyDrone();

            drone.Name = name;
            drone.Type = type;
            drone.BatteryCapacityMinutes = batteryCapacityMinutes;
            drone.CurrentBatteryPercent = 100;
            drone.PayloadCapacityKg = payloadCapacityKg;
            drone.Status = DroneStatus.Idle;
            drone.CurrentLat = currentLat;
            drone.CurrentLng = currentLng;
            drone.HasCamera = hasCamera;
            drone.HasLidar = hasLidar;
            drone.LastMaintenanceDate = DateTime.UtcNow;

            await _droneService.CreateDroneAsync(drone);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Drones/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var drone = await _droneService.GetDroneByIdAsync(id);
            if (drone == null) return NotFound();
            return View(drone);
        }

        // POST: /Drones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string name, int batteryCapacityMinutes,
            double payloadCapacityKg, double currentBatteryPercent, DroneStatus status,
            double currentLat, double currentLng, bool hasCamera, bool hasLidar)
        {
            var drone = await _droneService.GetDroneByIdAsync(id);
            if (drone == null) return NotFound();

            if (string.IsNullOrWhiteSpace(name))
            {
                ModelState.AddModelError("", "Name is required");
                return View(drone);
            }

            drone.Name = name;
            drone.BatteryCapacityMinutes = batteryCapacityMinutes;
            drone.PayloadCapacityKg = payloadCapacityKg;
            drone.CurrentBatteryPercent = currentBatteryPercent;
            drone.Status = status;
            drone.CurrentLat = currentLat;
            drone.CurrentLng = currentLng;
            drone.HasCamera = hasCamera;
            drone.HasLidar = hasLidar;

            await _droneService.UpdateDroneAsync(drone);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Drones/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var drone = await _droneService.GetDroneByIdAsync(id);
            if (drone == null) return NotFound();
            return View(drone);
        }

        // POST: /Drones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _droneService.DeleteDroneAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
