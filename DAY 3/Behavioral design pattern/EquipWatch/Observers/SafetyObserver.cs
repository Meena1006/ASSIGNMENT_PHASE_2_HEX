using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

// Fourth observer: added without changing Equipment.NotifyObservers().
public sealed class SafetyObserver : IEquipmentObserver
{
    public string Name => "Safety Team";

    public void Update(EquipmentNotification notification)
    {
        Console.WriteLine($"[SAFETY] Equipment status update: {notification}");
    }
}
