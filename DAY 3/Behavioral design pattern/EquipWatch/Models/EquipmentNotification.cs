namespace EquipWatch.Models;

// An immutable snapshot of one actual status change.
public sealed record EquipmentNotification(
    string EquipmentId,
    string EquipmentName,
    EquipmentStatus PreviousStatus,
    EquipmentStatus NewStatus,
    DateTimeOffset Timestamp)
{
    public override string ToString()
    {
        return $"[{Timestamp:yyyy-MM-dd HH:mm:ss zzz}] " +
               $"{EquipmentId} - {EquipmentName}: " +
               $"{PreviousStatus.ToDisplayText()} -> {NewStatus.ToDisplayText()}";
    }
}
