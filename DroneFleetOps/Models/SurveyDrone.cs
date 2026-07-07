namespace DroneFleetOps.Models
{
    /// <summary>
    /// Survey drones are equipped with cameras and/or LiDAR sensors.
    /// Suitability is determined by sensor capabilities matching mission requirements.
    /// </summary>
    public class SurveyDrone : Drone
    {
        /// <summary>
        /// A SurveyDrone is suitable if:
        /// 1. It is currently Idle
        /// 2. It has the required camera (if mission requires camera)
        /// 3. It has the required LiDAR (if mission requires LiDAR)
        /// 4. Its battery is above 25%
        /// </summary>
        public override bool IsSuitableForMission(Mission mission)
        {
            if (Status != DroneStatus.Idle) return false;
            if (mission.RequiresCamera && !HasCamera) return false;
            if (mission.RequiresLidar && !HasLidar) return false;
            if (CurrentBatteryPercent < 25.0) return false;
            return true;
        }

        public override string GetSuitabilityReason(Mission mission)
        {
            if (Status != DroneStatus.Idle)
                return $"Drone is {Status}, not available";
            if (mission.RequiresCamera && !HasCamera)
                return "Mission requires camera — this drone has none";
            if (mission.RequiresLidar && !HasLidar)
                return "Mission requires LiDAR — this drone has none";
            if (CurrentBatteryPercent < 25.0)
                return $"Battery too low ({CurrentBatteryPercent:F0}%)";
            return "Suitable — sensors and battery OK";
        }
    }
}
