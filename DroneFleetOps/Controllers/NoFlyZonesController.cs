using Microsoft.AspNetCore.Mvc;
using DroneFleetOps.Models;
using DroneFleetOps.Services;
using System.Text.Json;

namespace DroneFleetOps.Controllers
{
    public class NoFlyZonesController : Controller
    {
        private readonly INoFlyZoneService _service;

        public NoFlyZonesController(INoFlyZoneService service)
        {
            _service = service;
        }

        // GET: /NoFlyZones
        public async Task<IActionResult> Index()
        {
            var zones = await _service.GetAllAsync();
            return View(zones);
        }

        // GET: /NoFlyZones/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /NoFlyZones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string name, string coordinatesJson, bool isActive)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                ModelState.AddModelError("", "Name is required");
                return View();
            }

            // Validate coordinates JSON
            List<LatLng>? coords = null;
            try
            {
                coords = JsonSerializer.Deserialize<List<LatLng>>(coordinatesJson ?? "[]");
            }
            catch
            {
                ModelState.AddModelError("", "Invalid coordinate format. Use JSON array of {lat, lng} objects.");
                return View();
            }

            if (coords == null || coords.Count < 3)
            {
                ModelState.AddModelError("", "At least 3 coordinate points are required to form a polygon.");
                return View();
            }

            var zone = new NoFlyZone
            {
                Name = name,
                PolygonCoordinates = coordinatesJson!,
                IsActive = isActive
            };

            await _service.CreateAsync(zone);
            return RedirectToAction(nameof(Index));
        }

        // GET: /NoFlyZones/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var zone = await _service.GetByIdAsync(id);
            if (zone == null) return NotFound();
            return View(zone);
        }

        // POST: /NoFlyZones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string name, string coordinatesJson, bool isActive)
        {
            var zone = await _service.GetByIdAsync(id);
            if (zone == null) return NotFound();

            if (string.IsNullOrWhiteSpace(name))
            {
                ModelState.AddModelError("", "Name is required");
                return View(zone);
            }

            zone.Name = name;
            zone.PolygonCoordinates = coordinatesJson ?? zone.PolygonCoordinates;
            zone.IsActive = isActive;

            await _service.UpdateAsync(zone);
            return RedirectToAction(nameof(Index));
        }

        // POST: /NoFlyZones/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
