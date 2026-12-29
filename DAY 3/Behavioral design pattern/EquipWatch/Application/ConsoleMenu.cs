using EquipWatch.Interfaces;
using EquipWatch.Models;
using EquipWatch.Observers;

namespace EquipWatch.Application;

public sealed class ConsoleMenu
{
    private readonly AppSetup _app;

    public ConsoleMenu(AppSetup app)
    {
        _app = app;
    }

    public void Run()
    {
        Console.WriteLine("EquipWatch - Industrial Equipment Status Monitoring");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Display equipment statuses");
            Console.WriteLine("2. Subscribe an observer to equipment");
            Console.WriteLine("3. Unsubscribe an observer");
            Console.WriteLine("4. Change equipment status");
            Console.WriteLine("5. Display subscriptions");
            Console.WriteLine("6. Display audit history");
            Console.WriteLine("7. Demonstrate observer failure handling");
            Console.WriteLine("8. Exit");
            Console.Write("Enter your choice: ");

            string? input = Console.ReadLine();
            if (input is null)
                return;

            try
            {
                switch (input.Trim())
                {
                    case "1": DisplayEquipment(); break;
                    case "2": UpdateSubscription(subscribe: true); break;
                    case "3": UpdateSubscription(subscribe: false); break;
                    case "4": ChangeEquipmentStatus(); break;
                    case "5": DisplaySubscriptions(); break;
                    case "6": DisplayAuditHistory(); break;
                    case "7": DemonstrateFailure(); break;
                    case "8":
                        Console.WriteLine("Exiting EquipWatch.");
                        return;
                    default:
                        Console.WriteLine("Invalid menu option. Choose 1-8.");
                        break;
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Validation error: {ex.Message}");
            }
            catch (EndOfStreamException)
            {
                // Gracefully end the application if redirected input ends.
                return;
            }
        }
    }

    private void DisplayEquipment()
    {
        Console.WriteLine("\nCurrent equipment statuses:");
        foreach (Equipment equipment in _app.Monitoring.GetAllEquipment())
        {
            Console.WriteLine($"{equipment.EquipmentId} | {equipment.Name} | " +
                              equipment.Status.ToDisplayText());
        }
    }

    private Equipment SelectEquipment()
    {
        string equipmentId = ReadRequired("Enter equipment ID (EQ101 or EQ102): ");
        return _app.Monitoring.GetEquipment(equipmentId);
    }

    private IEquipmentObserver SelectObserver()
    {
        Console.WriteLine("Available observers:");

        for (int i = 0; i < _app.Observers.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_app.Observers[i].Name}");
        }

        string input = ReadRequired("Select observer: ");

        if (!int.TryParse(input, out int choice) ||
            choice < 1 || choice > _app.Observers.Count)
        {
            throw new ArgumentException("Invalid observer selection.");
        }

        return _app.Observers[choice - 1];
    }

    private void UpdateSubscription(bool subscribe)
    {
        Equipment equipment = SelectEquipment();
        IEquipmentObserver observer = SelectObserver();

        if (subscribe)
        {
            bool added = equipment.Subscribe(observer);
            Console.WriteLine(added
                ? $"{observer.Name} subscribed to {equipment.EquipmentId}."
                : $"{observer.Name} is already subscribed to {equipment.EquipmentId}.");
        }
        else
        {
            bool removed = equipment.Unsubscribe(observer);
            Console.WriteLine(removed
                ? $"{observer.Name} unsubscribed from {equipment.EquipmentId}."
                : $"{observer.Name} is not subscribed to {equipment.EquipmentId}.");
        }
    }

    private void ChangeEquipmentStatus()
    {
        Equipment equipment = SelectEquipment();
        Console.WriteLine($"Current status: {equipment.Status.ToDisplayText()}");

        foreach (EquipmentStatus status in Enum.GetValues<EquipmentStatus>())
        {
            Console.WriteLine($"{(int)status}. {status.ToDisplayText()}");
        }

        string input = ReadRequired("Select new status: ");

        if (!int.TryParse(input, out int choice) ||
            !Enum.IsDefined((EquipmentStatus)choice))
        {
            throw new ArgumentException("Invalid equipment status. Choose 1-4.");
        }

        bool changed = _app.Monitoring.ChangeStatus(
            equipment.EquipmentId, (EquipmentStatus)choice);

        Console.WriteLine(changed
            ? $"Status saved: {equipment.Status.ToDisplayText()}."
            : "Status is unchanged. No notification was published.");
    }

    private void DisplaySubscriptions()
    {
        Console.WriteLine("\nCurrent subscriptions:");

        foreach (Equipment equipment in _app.Monitoring.GetAllEquipment())
        {
            var observers = equipment.GetSubscriptions();
            string names = observers.Count == 0
                ? "(No subscribers)"
                : string.Join(", ", observers.Select(observer => observer.Name));

            Console.WriteLine($"{equipment.EquipmentId} - {equipment.Name}: {names}");
        }
    }

    private void DisplayAuditHistory()
    {
        var history = _app.Audit.GetHistory();
        Console.WriteLine($"\nAudit history ({history.Count} record(s)):");

        if (history.Count == 0)
        {
            Console.WriteLine("No audit records yet.");
            return;
        }

        foreach (EquipmentNotification notification in history)
        {
            Console.WriteLine(notification);
        }
    }

    private void DemonstrateFailure()
    {
        Equipment equipment = _app.Monitoring.GetEquipment("EQ101");
        var failingObserver = new FailingObserver();

        // Put a working observer AFTER the failing observer, even if the
        // dashboard was previously unsubscribed by the user.
        bool dashboardWasSubscribed = equipment.Unsubscribe(_app.Dashboard);
        equipment.Subscribe(failingObserver);
        equipment.Subscribe(_app.Dashboard);

        try
        {
            EquipmentStatus nextStatus = equipment.Status == EquipmentStatus.Running
                ? EquipmentStatus.Warning
                : EquipmentStatus.Running;

            Console.WriteLine("Demonstration: failing observer followed by dashboard.");
            equipment.ChangeStatus(nextStatus);
            Console.WriteLine($"Preserved status: {equipment.Status.ToDisplayText()}");
        }
        finally
        {
            equipment.Unsubscribe(failingObserver);
            if (!dashboardWasSubscribed)
                equipment.Unsubscribe(_app.Dashboard);

            Console.WriteLine("Temporary demonstration subscriptions cleaned up.");
        }
    }

    private static string ReadRequired(string prompt)
    {
        Console.Write(prompt);
        string? value = Console.ReadLine();
        if (value is null)
            throw new EndOfStreamException();
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Input cannot be empty.");
        return value.Trim();
    }
}
