using EquipWatch.Interfaces;

namespace EquipWatch.Models;

// Publisher (subject): maintains status and its own observer subscriptions.
public sealed class Equipment
{
    private readonly List<IEquipmentObserver> _observers = new();

    public string EquipmentId { get; }
    public string Name { get; }
    public EquipmentStatus Status { get; private set; }

    public Equipment(string equipmentId, string name, EquipmentStatus initialStatus)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(equipmentId);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (!Enum.IsDefined(initialStatus))
            throw new ArgumentException("Invalid initial status.", nameof(initialStatus));

        EquipmentId = equipmentId;
        Name = name;
        Status = initialStatus;
    }

    public bool Subscribe(IEquipmentObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);

        // Compare object identity: one observer instance per machine.
        if (_observers.Any(item => ReferenceEquals(item, observer)))
            return false;

        _observers.Add(observer);
        return true;
    }

    public bool Unsubscribe(IEquipmentObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);

        int index = _observers.FindIndex(item => ReferenceEquals(item, observer));
        if (index == -1)
            return false;

        _observers.RemoveAt(index);
        return true;
    }

    // Return a copy so callers cannot modify the publisher's private list.
    public IReadOnlyList<IEquipmentObserver> GetSubscriptions()
    {
        return _observers.ToArray();
    }

    public bool ChangeStatus(EquipmentStatus newStatus)
    {
        if (!Enum.IsDefined(newStatus))
            throw new ArgumentException("Invalid equipment status.", nameof(newStatus));

        if (Status == newStatus)
            return false;

        EquipmentStatus previousStatus = Status;

        // Commit the status before notifying observers.
        Status = newStatus;

        var notification = new EquipmentNotification(
            EquipmentId, Name, previousStatus, newStatus, DateTimeOffset.Now);

        NotifyObservers(notification);
        return true;
    }

    private void NotifyObservers(EquipmentNotification notification)
    {
        // Snapshot prevents mutation of the list during notification.
        foreach (IEquipmentObserver observer in _observers.ToArray())
        {
            try
            {
                observer.Update(notification);
            }
            catch (Exception ex)
            {
                // Isolate each observer so one failure does not stop delivery.
                Console.WriteLine($"[FAILURE] {observer.Name}: {ex.Message}");
            }
        }
    }
}
