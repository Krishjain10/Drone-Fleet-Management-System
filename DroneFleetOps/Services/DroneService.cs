using DroneFleetOps.Models;
using DroneFleetOps.Data.Repositories;

namespace DroneFleetOps.Services
{
    public class DroneService : IDroneService
    {
        private readonly IDroneRepository _droneRepo;

        public DroneService(IDroneRepository droneRepo)
        {
            _droneRepo = droneRepo;
        }

        public async Task<List<Drone>> GetAllDronesAsync(DroneStatus? statusFilter = null, DroneType? typeFilter = null)
        {
            return await _droneRepo.GetByStatusAndTypeAsync(statusFilter, typeFilter);
        }

        public async Task<Drone?> GetDroneByIdAsync(int id)
        {
            return await _droneRepo.GetByIdAsync(id);
        }

        public async Task<Drone?> GetDroneWithDetailsAsync(int id)
        {
            return await _droneRepo.GetByIdWithDetailsAsync(id);
        }

        public async Task CreateDroneAsync(Drone drone)
        {
            await _droneRepo.AddAsync(drone);
        }

        public async Task UpdateDroneAsync(Drone drone)
        {
            await _droneRepo.UpdateAsync(drone);
        }

        public async Task DeleteDroneAsync(int id)
        {
            await _droneRepo.DeleteAsync(id);
        }

        /// <summary>
        /// Auto-assigns the best-suited idle drone for a mission using polymorphic IsSuitableForMission.
        /// Selection criteria:
        /// 1. Must pass the type-specific suitability check (payload for delivery, sensors for survey)
        /// 2. Among suitable drones, pick the one with the highest battery percentage (most flight endurance)
        /// </summary>
        public async Task<Drone?> FindBestDroneForMissionAsync(Mission mission)
        {
            var idleDrones = await _droneRepo.GetIdleDronesAsync();

            // Use polymorphic dispatch — DeliveryDrone checks payload, SurveyDrone checks sensors
            var suitableDrones = idleDrones
                .Where(d => d.IsSuitableForMission(mission))
                .OrderByDescending(d => d.CurrentBatteryPercent)
                .ToList();

            return suitableDrones.FirstOrDefault();
        }

        public async Task<List<Drone>> GetIdleDronesAsync()
        {
            return await _droneRepo.GetIdleDronesAsync();
        }
    }
}
