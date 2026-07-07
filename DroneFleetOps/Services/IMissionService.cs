using DroneFleetOps.Models;
using DroneFleetOps.Models.ViewModels;

namespace DroneFleetOps.Services
{
    public interface IMissionService
    {
        Task<List<Mission>> GetAllMissionsAsync();
        Task<List<Mission>> GetActiveMissionsAsync();
        Task<Mission?> GetMissionByIdAsync(int id);
        Task<Mission?> GetMissionWithWaypointsAsync(int id);
        Task<(Mission Mission, RouteValidationResult Validation)> CreateMissionAsync(MissionCreateViewModel model);
        Task StartMissionAsync(int missionId);
        Task CompleteMissionAsync(int missionId);
        Task AbortMissionAsync(int missionId);
    }
}
