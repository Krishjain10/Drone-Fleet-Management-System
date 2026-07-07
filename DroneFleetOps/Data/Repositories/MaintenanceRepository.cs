using Microsoft.EntityFrameworkCore;
using DroneFleetOps.Models;

namespace DroneFleetOps.Data.Repositories
{
    public class MaintenanceRepository : IMaintenanceRepository
    {
        private readonly AppDbContext _context;

        public MaintenanceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<MaintenanceLog>> GetAllAsync()
        {
            return await _context.MaintenanceLogs
                .Include(m => m.Drone)
                .OrderByDescending(m => m.ScheduledDate)
                .ToListAsync();
        }

        public async Task<List<MaintenanceLog>> GetByDroneIdAsync(int droneId)
        {
            return await _context.MaintenanceLogs
                .Where(m => m.DroneId == droneId)
                .OrderByDescending(m => m.ScheduledDate)
                .ToListAsync();
        }

        public async Task<MaintenanceLog?> GetByIdAsync(int id)
        {
            return await _context.MaintenanceLogs
                .Include(m => m.Drone)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task AddAsync(MaintenanceLog log)
        {
            _context.MaintenanceLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(MaintenanceLog log)
        {
            _context.MaintenanceLogs.Update(log);
            await _context.SaveChangesAsync();
        }
    }
}
