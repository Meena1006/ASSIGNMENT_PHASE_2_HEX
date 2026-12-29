using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public sealed class MaintenanceObserver : IEquipmentObserver
{
    public string Name => "Maintenance Team";

    public void Update(EquipmentNotification notification)
    {
        if (notification.NewStatus is EquipmentStatus.Warning or EquipmentStatus.Stopped)
        {
            Console.WriteLine($"[MAINTENANCE ALERT] {notification}");
        }
    }
}
