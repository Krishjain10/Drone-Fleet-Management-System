using DroneFleetOps.Models.ViewModels;

namespace DroneFleetOps.Services
{
    public interface IMaintenanceScheduler
    {
        /// <summary>
        /// Returns all drones ranked by maintenance urgency using a min-heap.
        /// </summary>
        Task<List<MaintenanceDashboardItem>> GetMaintenancePriorityListAsync();

        /// <summary>
        /// Logs a completed maintenance action for a drone.
        /// </summary>
        Task LogMaintenanceAsync(int droneId, string reason);
    }
}
