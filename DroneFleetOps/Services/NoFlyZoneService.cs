using DroneFleetOps.Models;
using DroneFleetOps.Data.Repositories;

namespace DroneFleetOps.Services
{
    public class NoFlyZoneService : INoFlyZoneService
    {
        private readonly INoFlyZoneRepository _repo;

        public NoFlyZoneService(INoFlyZoneRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<NoFlyZone>> GetAllAsync() => await _repo.GetAllAsync();
        public async Task<List<NoFlyZone>> GetActiveAsync() => await _repo.GetActiveAsync();
        public async Task<NoFlyZone?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);
        public async Task CreateAsync(NoFlyZone zone) => await _repo.AddAsync(zone);
        public async Task UpdateAsync(NoFlyZone zone) => await _repo.UpdateAsync(zone);
        public async Task DeleteAsync(int id) => await _repo.DeleteAsync(id);
    }
}
