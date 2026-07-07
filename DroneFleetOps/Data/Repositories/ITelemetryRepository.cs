using DroneFleetOps.Models;

namespace DroneFleetOps.Data.Repositories
{
    public interface ITelemetryRepository
    {
        Task AddAsync(TelemetryLog log);
        Task AddRangeAsync(IEnumerable<TelemetryLog> logs);
        Task<List<TelemetryLog>> GetRecentByDroneIdAsync(int droneId, int count = 50);
        Task<TelemetryLog?> GetLatestByDroneIdAsync(int droneId);
    }
}
