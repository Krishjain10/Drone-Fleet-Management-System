namespace DroneFleetOps.Models
{
    public enum DroneType
    {
        Delivery,
        Survey
    }

    public enum DroneStatus
    {
        Idle,
        InFlight,
        Charging,
        Maintenance
    }

    public enum MissionStatus
    {
        Pending,
        Assigned,
        InProgress,
        Completed,
        Aborted
    }

    public enum MaintenanceStatus
    {
        Scheduled,
        Completed,
        Overdue
    }
}
