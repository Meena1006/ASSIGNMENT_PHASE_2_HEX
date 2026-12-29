using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public sealed class DashboardObserver : IEquipmentObserver
{
    public string Name => "Production Dashboard";

    public void Update(EquipmentNotification notification)
    {
        Console.WriteLine($"[DASHBOARD] {notification}");
    }
}
