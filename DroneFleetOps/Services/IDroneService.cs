using DroneFleetOps.Models;

namespace DroneFleetOps.Services
{
    public interface IDroneService
    {
        Task<List<Drone>> GetAllDronesAsync(DroneStatus? statusFilter = null, DroneType? typeFilter = null);
        Task<Drone?> GetDroneByIdAsync(int id);
        Task<Drone?> GetDroneWithDetailsAsync(int id);
        Task CreateDroneAsync(Drone drone);
        Task UpdateDroneAsync(Drone drone);
        Task DeleteDroneAsync(int id);
        Task<Drone?> FindBestDroneForMissionAsync(Mission mission);
        Task<List<Drone>> GetIdleDronesAsync();
    }
}
