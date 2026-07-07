using Microsoft.EntityFrameworkCore;
using DroneFleetOps.Models;

namespace DroneFleetOps.Data.Repositories
{
    public class TelemetryRepository : ITelemetryRepository
    {
        private readonly AppDbContext _context;

        public TelemetryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TelemetryLog log)
        {
            _context.TelemetryLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task AddRangeAsync(IEnumerable<TelemetryLog> logs)
        {
            _context.TelemetryLogs.AddRange(logs);
            await _context.SaveChangesAsync();
        }

        public async Task<List<TelemetryLog>> GetRecentByDroneIdAsync(int droneId, int count = 50)
        {
            return await _context.TelemetryLogs
                .Where(t => t.DroneId == droneId)
                .OrderByDescending(t => t.Timestamp)
                .Take(count)
                .ToListAsync();
        }

        public async Task<TelemetryLog?> GetLatestByDroneIdAsync(int droneId)
        {
            return await _context.TelemetryLogs
                .Where(t => t.DroneId == droneId)
                .OrderByDescending(t => t.Timestamp)
                .FirstOrDefaultAsync();
        }
    }
}
