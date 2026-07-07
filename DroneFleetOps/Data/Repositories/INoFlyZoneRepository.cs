using DroneFleetOps.Models;

namespace DroneFleetOps.Data.Repositories
{
    public interface INoFlyZoneRepository
    {
        Task<List<NoFlyZone>> GetAllAsync();
        Task<List<NoFlyZone>> GetActiveAsync();
        Task<NoFlyZone?> GetByIdAsync(int id);
        Task AddAsync(NoFlyZone zone);
        Task UpdateAsync(NoFlyZone zone);
        Task DeleteAsync(int id);
    }
}
