using DroneFleetOps.Models;
using DroneFleetOps.Models.ViewModels;
using DroneFleetOps.Data.Repositories;

namespace DroneFleetOps.Services
{
    /// <summary>
    /// Maintenance scheduler using a priority queue (min-heap) to rank drones by maintenance urgency.
    ///
    /// WHY A HEAP?
    /// ──────────
    /// A min-heap (PriorityQueue in .NET 6+) provides:
    ///   - O(log n) insert: adding a drone's urgency score
    ///   - O(log n) extract-min: getting the most urgent drone
    ///   - O(n log n) to build the full priority list
    ///
    /// Alternative: sorting a list every time → also O(n log n), BUT:
    ///   - Re-sorting after a single update requires O(n log n) again
    ///   - A heap allows O(log n) updates when a drone's score changes (e.g., after maintenance)
    ///   - For a growing fleet, the heap advantage compounds
    ///
    /// For our use case (dashboard refresh), we build the full sorted list, so the asymptotic
    /// cost is similar. However, the heap is the correct data structure choice because:
    ///   1. It naturally models "highest priority first" semantics
    ///   2. If we later need real-time updates (SignalR push), we can maintain the heap
    ///      incrementally instead of re-sorting the entire fleet
    ///   3. Extract-min is O(1) peek, which is optimal for "show top N urgent drones"
    ///
    /// URGENCY SCORING
    /// ───────────────
    /// urgencyScore = (100 - batteryPercent) × 0.4
    ///              + flightHoursSinceLastMaint × 0.3
    ///              + daysSinceLastMaintenance × 0.3
    ///
    /// Higher score = more urgent = should be maintained sooner.
    /// </summary>
    public class MaintenanceScheduler : IMaintenanceScheduler
    {
        private readonly IDroneRepository _droneRepo;
        private readonly IMaintenanceRepository _maintenanceRepo;

        public MaintenanceScheduler(IDroneRepository droneRepo, IMaintenanceRepository maintenanceRepo)
        {
            _droneRepo = droneRepo;
            _maintenanceRepo = maintenanceRepo;
        }

        public async Task<List<MaintenanceDashboardItem>> GetMaintenancePriorityListAsync()
        {
            var drones = await _droneRepo.GetAllAsync();

            // Build a min-heap (PriorityQueue) where HIGHER urgency scores come first.
            // .NET PriorityQueue is a min-heap, so we negate scores to get max-first behavior.
            var priorityQueue = new PriorityQueue<MaintenanceDashboardItem, double>();

            foreach (var drone in drones)
            {
                var item = CalculateUrgency(drone);
                // Negate score because PriorityQueue is min-heap; we want highest urgency first
                priorityQueue.Enqueue(item, -item.UrgencyScore);
            }

            // Extract all items in priority order — O(n log n) total
            var result = new List<MaintenanceDashboardItem>();
            while (priorityQueue.Count > 0)
            {
                result.Add(priorityQueue.Dequeue());
            }

            return result;
        }

        public async Task LogMaintenanceAsync(int droneId, string reason)
        {
            var drone = await _droneRepo.GetByIdAsync(droneId);
            if (drone == null) return;

            // Create maintenance log entry
            var log = new MaintenanceLog
            {
                DroneId = droneId,
                ScheduledDate = DateTime.UtcNow,
                CompletedDate = DateTime.UtcNow,
                Reason = reason,
                Status = MaintenanceStatus.Completed
            };
            await _maintenanceRepo.AddAsync(log);

            // Reset drone maintenance counters
            drone.LastMaintenanceDate = DateTime.UtcNow;
            drone.FlightHoursTotal = 0; // Reset flight hours after maintenance
            drone.CurrentBatteryPercent = 100; // Assume full charge after maintenance
            drone.Status = DroneStatus.Idle;
            await _droneRepo.UpdateAsync(drone);
        }

        private MaintenanceDashboardItem CalculateUrgency(Drone drone)
        {
            double daysSinceLastMaintenance = (DateTime.UtcNow - drone.LastMaintenanceDate).TotalDays;

            // Urgency scoring formula
            double urgencyScore =
                (100.0 - drone.CurrentBatteryPercent) * 0.4 +   // Low battery → high urgency
                drone.FlightHoursTotal * 0.3 +                    // More flight hours → higher urgency
                daysSinceLastMaintenance * 0.3;                   // Longer since maintenance → higher urgency

            // Classify urgency level
            string urgencyLevel = urgencyScore switch
            {
                >= 80 => "Critical",
                >= 50 => "High",
                >= 25 => "Medium",
                _ => "Low"
            };

            return new MaintenanceDashboardItem
            {
                DroneId = drone.Id,
                DroneName = drone.Name,
                DroneType = drone.Type.ToString(),
                Status = drone.Status.ToString(),
                BatteryPercent = drone.CurrentBatteryPercent,
                FlightHoursTotal = drone.FlightHoursTotal,
                LastMaintenanceDate = drone.LastMaintenanceDate,
                UrgencyScore = Math.Round(urgencyScore, 1),
                UrgencyLevel = urgencyLevel
            };
        }
    }
}
