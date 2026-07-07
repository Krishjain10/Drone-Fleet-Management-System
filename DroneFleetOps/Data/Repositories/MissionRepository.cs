using Microsoft.EntityFrameworkCore;
using DroneFleetOps.Models;

namespace DroneFleetOps.Data.Repositories
{
    public class MissionRepository : IMissionRepository
    {
        private readonly AppDbContext _context;

        public MissionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Mission>> GetAllAsync()
        {
            return await _context.Missions
                .Include(m => m.Drone)
                .Include(m => m.Waypoints.OrderBy(w => w.SequenceOrder))
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Mission>> GetActiveMissionsAsync()
        {
            return await _context.Missions
                .Include(m => m.Drone)
                .Include(m => m.Waypoints.OrderBy(w => w.SequenceOrder))
                .Where(m => m.Status == MissionStatus.InProgress || m.Status == MissionStatus.Assigned)
                .ToListAsync();
        }

        public async Task<Mission?> GetByIdAsync(int id)
        {
            return await _context.Missions.FindAsync(id);
        }

        public async Task<Mission?> GetByIdWithWaypointsAsync(int id)
        {
            return await _context.Missions
                .Include(m => m.Drone)
                .Include(m => m.Waypoints.OrderBy(w => w.SequenceOrder))
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<List<Mission>> GetByDroneIdAsync(int droneId)
        {
            return await _context.Missions
                .Where(m => m.DroneId == droneId)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
        }

        public async Task<Mission?> GetInProgressMissionForDroneAsync(int droneId)
        {
            return await _context.Missions
                .Include(m => m.Waypoints.OrderBy(w => w.SequenceOrder))
                .FirstOrDefaultAsync(m => m.DroneId == droneId && m.Status == MissionStatus.InProgress);
        }

        public async Task AddAsync(Mission mission)
        {
            _context.Missions.Add(mission);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Mission mission)
        {
            _context.Missions.Update(mission);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var mission = await _context.Missions.FindAsync(id);
            if (mission != null)
            {
                _context.Missions.Remove(mission);
                await _context.SaveChangesAsync();
            }
        }
    }
}
