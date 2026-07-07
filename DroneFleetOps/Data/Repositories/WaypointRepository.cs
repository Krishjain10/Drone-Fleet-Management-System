using Microsoft.EntityFrameworkCore;
using DroneFleetOps.Models;

namespace DroneFleetOps.Data.Repositories
{
    public class WaypointRepository : IWaypointRepository
    {
        private readonly AppDbContext _context;

        public WaypointRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Waypoint>> GetByMissionIdAsync(int missionId)
        {
            return await _context.Waypoints
                .Where(w => w.MissionId == missionId)
                .OrderBy(w => w.SequenceOrder)
                .ToListAsync();
        }

        public async Task AddRangeAsync(IEnumerable<Waypoint> waypoints)
        {
            _context.Waypoints.AddRange(waypoints);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteByMissionIdAsync(int missionId)
        {
            var waypoints = await _context.Waypoints
                .Where(w => w.MissionId == missionId)
                .ToListAsync();
            _context.Waypoints.RemoveRange(waypoints);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateRangeAsync(IEnumerable<Waypoint> waypoints)
        {
            _context.Waypoints.UpdateRange(waypoints);
            await _context.SaveChangesAsync();
        }
    }
}
