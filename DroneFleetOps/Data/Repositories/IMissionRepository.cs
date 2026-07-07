using DroneFleetOps.Models;

namespace DroneFleetOps.Data.Repositories
{
    public interface IMissionRepository
    {
        Task<List<Mission>> GetAllAsync();
        Task<List<Mission>> GetActiveMissionsAsync();
        Task<Mission?> GetByIdAsync(int id);
        Task<Mission?> GetByIdWithWaypointsAsync(int id);
        Task<List<Mission>> GetByDroneIdAsync(int droneId);
        Task<Mission?> GetInProgressMissionForDroneAsync(int droneId);
        Task AddAsync(Mission mission);
        Task UpdateAsync(Mission mission);
        Task DeleteAsync(int id);
    }
}
