using DroneFleetOps.Models;

namespace DroneFleetOps.Data.Repositories
{
    public interface IDroneRepository
    {
        Task<List<Drone>> GetAllAsync();
        Task<List<Drone>> GetByStatusAsync(DroneStatus status);
        Task<List<Drone>> GetByTypeAsync(DroneType type);
        Task<List<Drone>> GetByStatusAndTypeAsync(DroneStatus? status, DroneType? type);
        Task<Drone?> GetByIdAsync(int id);
        Task<Drone?> GetByIdWithDetailsAsync(int id);
        Task AddAsync(Drone drone);
        Task UpdateAsync(Drone drone);
        Task DeleteAsync(int id);
        Task<List<Drone>> GetIdleDronesAsync();
        Task<List<Drone>> GetInFlightDronesAsync();
    }
}
