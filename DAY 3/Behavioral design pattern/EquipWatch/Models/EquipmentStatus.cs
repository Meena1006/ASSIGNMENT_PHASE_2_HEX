namespace EquipWatch.Models;

public enum EquipmentStatus
{
    Running = 1,
    Warning = 2,
    Stopped = 3,
    UnderMaintenance = 4
}

public static class EquipmentStatusExtensions
{
    public static string ToDisplayText(this EquipmentStatus status)
    {
        return status == EquipmentStatus.UnderMaintenance
            ? "Under Maintenance"
            : status.ToString();
    }
}
