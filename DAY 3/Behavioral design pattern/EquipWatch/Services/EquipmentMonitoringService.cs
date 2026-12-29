using EquipWatch.Models;

namespace EquipWatch.Services;

// Manages equipment lookup; does not know concrete observer classes.
public sealed class EquipmentMonitoringService
{
    private readonly Dictionary<string, Equipment> _equipment =
        new(StringComparer.OrdinalIgnoreCase);

    public EquipmentMonitoringService()
    {
        _equipment.Add("EQ101",
            new Equipment("EQ101", "Hydraulic Press", EquipmentStatus.Running));

        _equipment.Add("EQ102",
            new Equipment("EQ102", "Packaging Conveyor", EquipmentStatus.Running));
    }

    public IReadOnlyList<Equipment> GetAllEquipment()
    {
        return _equipment.Values.ToArray();
    }

    public Equipment GetEquipment(string equipmentId)
    {
        if (string.IsNullOrWhiteSpace(equipmentId) ||
            !_equipment.TryGetValue(equipmentId.Trim(), out Equipment? equipment))
        {
            throw new ArgumentException($"Unknown equipment ID: '{equipmentId}'.");
        }

        return equipment;
    }

    public bool ChangeStatus(string equipmentId, EquipmentStatus status)
    {
        return GetEquipment(equipmentId).ChangeStatus(status);
    }
}
