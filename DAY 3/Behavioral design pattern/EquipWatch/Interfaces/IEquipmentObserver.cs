using EquipWatch.Models;

namespace EquipWatch.Interfaces;

// All observers implement this common notification contract.
public interface IEquipmentObserver
{
    string Name { get; }
    void Update(EquipmentNotification notification);
}
