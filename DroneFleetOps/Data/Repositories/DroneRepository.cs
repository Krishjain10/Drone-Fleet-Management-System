using Microsoft.EntityFrameworkCore;
using DroneFleetOps.Models;

namespace DroneFleetOps.Data.Repositories
{
    public class DroneRepository : IDroneRepository
    {
        private readonly AppDbContext _context;

        public DroneRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Drone>> GetAllAsync()
        {
            return await _context.Drones.ToListAsync();
        }

        public async Task<List<Drone>> GetByStatusAsync(DroneStatus status)
        {
            return await _context.Drones.Where(d => d.Status == status).ToListAsync();
        }

        public async Task<List<Drone>> GetByTypeAsync(DroneType type)
        {
            return await _context.Drones.Where(d => d.Type == type).ToListAsync();
        }

        public async Task<List<Drone>> GetByStatusAndTypeAsync(DroneStatus? status, DroneType? type)
        {
            var query = _context.Drones.AsQueryable();
            if (status.HasValue) query = query.Where(d => d.Status == status.Value);
            if (type.HasValue) query = query.Where(d => d.Type == type.Value);
            return await query.ToListAsync();
        }

        public async Task<Drone?> GetByIdAsync(int id)
        {
            return await _context.Drones.FindAsync(id);
        }

        public async Task<Drone?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Drones
                .Include(d => d.Missions.OrderByDescending(m => m.CreatedAt))
                .Include(d => d.MaintenanceLogs.OrderByDescending(m => m.ScheduledDate))
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task AddAsync(Drone drone)
        {
            _context.Drones.Add(drone);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Drone drone)
        {
            _context.Drones.Update(drone);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var drone = await _context.Drones.FindAsync(id);
            if (drone != null)
            {
                _context.Drones.Remove(drone);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Drone>> GetIdleDronesAsync()
        {
            return await _context.Drones
                .Where(d => d.Status == DroneStatus.Idle)
                .ToListAsync();
        }

        public async Task<List<Drone>> GetInFlightDronesAsync()
        {
            return await _context.Drones
                .Where(d => d.Status == DroneStatus.InFlight)
                .Include(d => d.Missions.Where(m => m.Status == MissionStatus.InProgress))
                    .ThenInclude(m => m.Waypoints.OrderBy(w => w.SequenceOrder))
                .ToListAsync();
        }
    }
}
