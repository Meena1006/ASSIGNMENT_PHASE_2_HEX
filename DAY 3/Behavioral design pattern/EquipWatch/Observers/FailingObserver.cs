using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

// Demonstration only: always fails when notified.
public sealed class FailingObserver : IEquipmentObserver
{
    public string Name => "Failing Test Observer";

    public void Update(EquipmentNotification notification)
    {
        throw new InvalidOperationException("Intentional notification failure.");
    }
}
