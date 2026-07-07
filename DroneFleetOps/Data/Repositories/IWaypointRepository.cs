using DroneFleetOps.Models;

namespace DroneFleetOps.Data.Repositories
{
    public interface IWaypointRepository
    {
        Task<List<Waypoint>> GetByMissionIdAsync(int missionId);
        Task AddRangeAsync(IEnumerable<Waypoint> waypoints);
        Task DeleteByMissionIdAsync(int missionId);
        Task UpdateRangeAsync(IEnumerable<Waypoint> waypoints);
    }
}
