using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public sealed class AuditObserver : IEquipmentObserver
{
    private readonly List<EquipmentNotification> _history = new();

    public string Name => "Audit Department";

    public void Update(EquipmentNotification notification)
    {
        _history.Add(notification);
        Console.WriteLine($"[AUDIT] Recorded: {notification}");
    }

    public IReadOnlyList<EquipmentNotification> GetHistory()
    {
        return _history.AsReadOnly();
    }
}
