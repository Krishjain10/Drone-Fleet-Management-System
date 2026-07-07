using Microsoft.AspNetCore.Mvc;
using DroneFleetOps.Services;

namespace DroneFleetOps.Controllers
{
    public class MaintenanceController : Controller
    {
        private readonly IMaintenanceScheduler _scheduler;

        public MaintenanceController(IMaintenanceScheduler scheduler)
        {
            _scheduler = scheduler;
        }

        // GET: /Maintenance
        public async Task<IActionResult> Index()
        {
            var priorityList = await _scheduler.GetMaintenancePriorityListAsync();
            return View(priorityList);
        }

        // POST: /Maintenance/LogMaintenance
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogMaintenance(int droneId, string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                reason = "Routine maintenance";
            }

            await _scheduler.LogMaintenanceAsync(droneId, reason);
            TempData["Success"] = "Maintenance logged successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
