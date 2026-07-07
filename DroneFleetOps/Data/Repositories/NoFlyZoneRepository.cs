using Microsoft.EntityFrameworkCore;
using DroneFleetOps.Models;

namespace DroneFleetOps.Data.Repositories
{
    public class NoFlyZoneRepository : INoFlyZoneRepository
    {
        private readonly AppDbContext _context;

        public NoFlyZoneRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<NoFlyZone>> GetAllAsync()
        {
            return await _context.NoFlyZones.ToListAsync();
        }

        public async Task<List<NoFlyZone>> GetActiveAsync()
        {
            return await _context.NoFlyZones
                .Where(z => z.IsActive)
                .ToListAsync();
        }

        public async Task<NoFlyZone?> GetByIdAsync(int id)
        {
            return await _context.NoFlyZones.FindAsync(id);
        }

        public async Task AddAsync(NoFlyZone zone)
        {
            _context.NoFlyZones.Add(zone);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(NoFlyZone zone)
        {
            _context.NoFlyZones.Update(zone);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var zone = await _context.NoFlyZones.FindAsync(id);
            if (zone != null)
            {
                _context.NoFlyZones.Remove(zone);
                await _context.SaveChangesAsync();
            }
        }
    }
}
