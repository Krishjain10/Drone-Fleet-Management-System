using DroneFleetOps.Models;

namespace DroneFleetOps.Services
{
    public interface INoFlyZoneService
    {
        Task<List<NoFlyZone>> GetAllAsync();
        Task<List<NoFlyZone>> GetActiveAsync();
        Task<NoFlyZone?> GetByIdAsync(int id);
        Task CreateAsync(NoFlyZone zone);
        Task UpdateAsync(NoFlyZone zone);
        Task DeleteAsync(int id);
    }
}
