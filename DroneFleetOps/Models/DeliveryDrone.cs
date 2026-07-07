namespace DroneFleetOps.Models
{
    /// <summary>
    /// Delivery drones are optimized for carrying packages.
    /// Suitability is determined by payload capacity and battery level.
    /// </summary>
    public class DeliveryDrone : Drone
    {
        /// <summary>
        /// A DeliveryDrone is suitable if:
        /// 1. It is currently Idle (available for assignment)
        /// 2. Its payload capacity meets or exceeds the mission's required payload
        /// 3. Its battery is above 25% (enough for a mission)
        /// </summary>
        public override bool IsSuitableForMission(Mission mission)
        {
            if (Status != DroneStatus.Idle) return false;
            if (PayloadCapacityKg < mission.RequiredPayloadKg) return false;
            if (CurrentBatteryPercent < 25.0) return false;
            return true;
        }

        public override string GetSuitabilityReason(Mission mission)
        {
            if (Status != DroneStatus.Idle)
                return $"Drone is {Status}, not available";
            if (PayloadCapacityKg < mission.RequiredPayloadKg)
                return $"Payload capacity {PayloadCapacityKg}kg < required {mission.RequiredPayloadKg}kg";
            if (CurrentBatteryPercent < 25.0)
                return $"Battery too low ({CurrentBatteryPercent:F0}%)";
            return "Suitable — payload and battery OK";
        }
    }
}
