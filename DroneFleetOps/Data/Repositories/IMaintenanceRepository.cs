using DroneFleetOps.Models;

namespace DroneFleetOps.Data.Repositories
{
    public interface IMaintenanceRepository
    {
        Task<List<MaintenanceLog>> GetAllAsync();
        Task<List<MaintenanceLog>> GetByDroneIdAsync(int droneId);
        Task<MaintenanceLog?> GetByIdAsync(int id);
        Task AddAsync(MaintenanceLog log);
        Task UpdateAsync(MaintenanceLog log);
    }
}
