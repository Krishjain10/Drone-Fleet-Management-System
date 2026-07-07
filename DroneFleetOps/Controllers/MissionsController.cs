using Microsoft.AspNetCore.Mvc;
using DroneFleetOps.Models;
using DroneFleetOps.Models.ViewModels;
using DroneFleetOps.Services;

namespace DroneFleetOps.Controllers
{
    public class MissionsController : Controller
    {
        private readonly IMissionService _missionService;
        private readonly IDroneService _droneService;

        public MissionsController(IMissionService missionService, IDroneService droneService)
        {
            _missionService = missionService;
            _droneService = droneService;
        }

        // GET: /Missions
        public async Task<IActionResult> Index()
        {
            var missions = await _missionService.GetAllMissionsAsync();
            return View(missions);
        }

        // GET: /Missions/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var mission = await _missionService.GetMissionWithWaypointsAsync(id);
            if (mission == null) return NotFound();
            return View(mission);
        }

        // GET: /Missions/Create
        public async Task<IActionResult> Create()
        {
            var idleDrones = await _droneService.GetIdleDronesAsync();
            var model = new MissionCreateViewModel
            {
                AvailableDrones = idleDrones
            };
            return View(model);
        }

        // POST: /Missions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] string name, [FromForm] int? droneId,
            [FromForm] bool autoAssign, [FromForm] double requiredPayloadKg,
            [FromForm] bool requiresCamera, [FromForm] bool requiresLidar,
            [FromForm] string waypointsJson)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                ModelState.AddModelError("", "Mission name is required");
                var idleDrones = await _droneService.GetIdleDronesAsync();
                return View(new MissionCreateViewModel { AvailableDrones = idleDrones });
            }

            var waypoints = new List<WaypointInput>();
            if (!string.IsNullOrWhiteSpace(waypointsJson))
            {
                try
                {
                    waypoints = System.Text.Json.JsonSerializer.Deserialize<List<WaypointInput>>(waypointsJson)
                                ?? new List<WaypointInput>();
                }
                catch { }
            }

            if (waypoints.Count < 2)
            {
                ModelState.AddModelError("", "At least 2 waypoints are required");
                var idleDrones = await _droneService.GetIdleDronesAsync();
                return View(new MissionCreateViewModel { AvailableDrones = idleDrones });
            }

            var model = new MissionCreateViewModel
            {
                Name = name,
                DroneId = droneId,
                AutoAssign = autoAssign,
                RequiredPayloadKg = requiredPayloadKg,
                RequiresCamera = requiresCamera,
                RequiresLidar = requiresLidar,
                Waypoints = waypoints
            };

            var (mission, validation) = await _missionService.CreateMissionAsync(model);

            if (!validation.IsValid)
            {
                TempData["ValidationErrors"] = System.Text.Json.JsonSerializer.Serialize(validation.Errors);
                TempData["ValidationWarnings"] = System.Text.Json.JsonSerializer.Serialize(validation.Warnings);
            }

            TempData["TotalDistance"] = validation.TotalDistanceKm.ToString("F2");
            TempData["MissionCreated"] = "true";

            return RedirectToAction(nameof(Details), new { id = mission.Id });
        }

        // POST: /Missions/Start/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Start(int id)
        {
            await _missionService.StartMissionAsync(id);
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: /Missions/Abort/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Abort(int id)
        {
            await _missionService.AbortMissionAsync(id);
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
