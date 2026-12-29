using EquipWatch.Application;
using EquipWatch.Models;
using EquipWatch.Observers;

namespace EquipWatch.Tests;

// Dependency-free acceptance test runner. Uses a fresh AppSetup every time.
public static class AcceptanceDemo
{
    public static int Run()
    {
        var app = new AppSetup();
        var eq101 = app.Monitoring.GetEquipment("EQ101");
        var eq102 = app.Monitoring.GetEquipment("EQ102");
        int passed = 0;

        Console.WriteLine("EquipWatch - Acceptance tests");

        try
        {
            Check(eq101.GetSubscriptions().Count == 3, "EQ101 initial subscriptions");
            Check(eq102.GetSubscriptions().Count == 1, "EQ102 initial subscriptions");

            RunCase("O01", "Warning notifies all three standard observers", () =>
            {
                string output = Capture(() =>
                    Check(eq101.ChangeStatus(EquipmentStatus.Warning), "Status must change"));

                Check(Count(output, "[MAINTENANCE ALERT]") == 1, "Maintenance alert missing");
                Check(Count(output, "[DASHBOARD]") == 1, "Dashboard update missing");
                Check(Count(output, "[AUDIT]") == 1, "Audit notification missing");
                var history = app.Audit.GetHistory();
                Check(history.Count == 1, "Expected one audit entry");

                EquipmentNotification entry = history[0];
                Check(entry.EquipmentId == "EQ101" &&
                      entry.EquipmentName == "Hydraulic Press" &&
                      entry.PreviousStatus == EquipmentStatus.Running &&
                      entry.NewStatus == EquipmentStatus.Warning &&
                      entry.Timestamp != default, "Incomplete notification data");
            });

            RunCase("O02", "Unchanged status publishes nothing", () =>
            {
                string output = Capture(() =>
                    Check(!eq101.ChangeStatus(EquipmentStatus.Warning), "Change must be ignored"));
                Check(output.Length == 0, "Unexpected notification");
                Check(app.Audit.GetHistory().Count == 1, "Audit history must remain unchanged");
            });

            RunCase("O03", "Unsubscribe maintenance", () =>
            {
                Check(eq101.Unsubscribe(app.Maintenance), "Removal failed");
                Check(!eq101.GetSubscriptions().Contains(app.Maintenance),
                    "Maintenance is still subscribed");
            });

            RunCase("O04", "Stopped notifies dashboard and audit only", () =>
            {
                string output = Capture(() => eq101.ChangeStatus(EquipmentStatus.Stopped));
                Check(Count(output, "[MAINTENANCE ALERT]") == 0, "Maintenance should not receive event");
                Check(Count(output, "[DASHBOARD]") == 1, "Dashboard update missing");
                Check(Count(output, "[AUDIT]") == 1, "Audit notification missing");
                Check(app.Audit.GetHistory().Count == 2, "Expected two audit entries");
            });

            RunCase("O05", "EQ102 notifies only dashboard", () =>
            {
                string output = Capture(() => eq102.ChangeStatus(EquipmentStatus.Warning));
                Check(Count(output, "[DASHBOARD]") == 1, "Dashboard update missing");
                Check(Count(output, "[MAINTENANCE ALERT]") == 0 &&
                      Count(output, "[AUDIT]") == 0 &&
                      Count(output, "[SAFETY]") == 0, "Unexpected observer received event");
                Check(app.Audit.GetHistory().Count == 2, "EQ102 must not enter audit history");
            });

            RunCase("O06", "Duplicate subscription blocked; one dashboard update", () =>
            {
                Check(!eq102.Subscribe(app.Dashboard), "Duplicate subscription was accepted");
                Check(!eq102.Subscribe(app.Dashboard), "Second duplicate was accepted");
                Check(eq102.GetSubscriptions().Count == 1, "Expected one registered observer");
                string output = Capture(() => eq102.ChangeStatus(EquipmentStatus.Running));
                Check(Count(output, "[DASHBOARD]") == 1, "Duplicate notifications detected");
            });

            RunCase("O07", "Unknown equipment rejected without notification", () =>
            {
                string output = Capture(() =>
                {
                    try
                    {
                        app.Monitoring.ChangeStatus("EQ999", EquipmentStatus.Stopped);
                        throw new InvalidOperationException("Unknown ID was accepted");
                    }
                    catch (ArgumentException ex)
                    {
                        Check(ex.Message.Contains("Unknown equipment ID"), "Wrong validation message");
                        Console.WriteLine($"Validation error: {ex.Message}");
                    }
                });

                Check(Count(output, "[DASHBOARD]") == 0 &&
                      Count(output, "[AUDIT]") == 0 &&
                      Count(output, "[MAINTENANCE ALERT]") == 0,
                      "Invalid equipment produced notifications");
                Check(app.Audit.GetHistory().Count == 2, "Invalid ID changed audit history");
            });

            RunCase("O08", "Failure is isolated and status is preserved", () =>
            {
                var failing = new FailingObserver();

                // Re-register dashboard AFTER failing so continuation is proven.
                Check(eq101.Unsubscribe(app.Dashboard), "Dashboard removal failed");
                Check(eq101.Subscribe(failing), "Failing observer registration failed");
                Check(eq101.Subscribe(app.Dashboard), "Dashboard re-registration failed");

                string output = Capture(() => eq101.ChangeStatus(EquipmentStatus.Running));
                int failureIndex = output.IndexOf("[FAILURE] Failing Test Observer",
                    StringComparison.Ordinal);
                int dashboardIndex = output.IndexOf("[DASHBOARD]", StringComparison.Ordinal);

                Check(failureIndex >= 0, "Failure was not reported");
                Check(dashboardIndex > failureIndex, "Dashboard did not run after failure");
                Check(app.Audit.GetHistory().Count == 3, "Audit did not record the event");
                Check(eq101.Status == EquipmentStatus.Running, "Status was rolled back");
                eq101.Unsubscribe(failing);
            });

            RunCase("O09", "Absent observer unregistration handled", () =>
            {
                int countBefore = eq101.GetSubscriptions().Count;
                Check(!eq101.Unsubscribe(app.Maintenance), "Absent observer was reported removed");
                Check(eq101.GetSubscriptions().Count == countBefore, "Other subscriptions changed");
            });

            RunCase("O10", "New observer receives notifications", () =>
            {
                Check(eq101.Subscribe(app.Safety), "Safety observer registration failed");
                string output = Capture(() => eq101.ChangeStatus(EquipmentStatus.Warning));
                Check(Count(output, "[SAFETY]") == 1, "New observer received no event");
                Check(Count(output, "[DASHBOARD]") == 1 &&
                      Count(output, "[AUDIT]") == 1, "Existing observers stopped receiving events");
                Check(Count(output, "[MAINTENANCE ALERT]") == 0, "Removed observer was notified");
            });

            // Extra edge cases beyond the required ten scenarios.
            Console.WriteLine("\nAdditional checks:");
            string invalidOutput = Capture(() =>
            {
                try
                {
                    eq101.ChangeStatus((EquipmentStatus)99);
                    throw new InvalidOperationException("Invalid status was accepted");
                }
                catch (ArgumentException) { }
            });
            Check(invalidOutput.Length == 0 && eq101.Status == EquipmentStatus.Warning,
                "Invalid status changed equipment or published events");
            Console.WriteLine("PASS: invalid enum value rejected");

            eq101.Subscribe(app.Maintenance);
            string irrelevantOutput = Capture(() =>
                eq101.ChangeStatus(EquipmentStatus.UnderMaintenance));
            Check(Count(irrelevantOutput, "[MAINTENANCE ALERT]") == 0 &&
                  Count(irrelevantOutput, "[DASHBOARD]") == 1,
                  "Maintenance alerted for irrelevant status");
            Console.WriteLine("PASS: maintenance ignores Under Maintenance");

            string runningOutput = Capture(() => eq101.ChangeStatus(EquipmentStatus.Running));
            Check(Count(runningOutput, "[MAINTENANCE ALERT]") == 0,
                "Maintenance alerted for Running");
            Console.WriteLine("PASS: maintenance ignores Running");

            eq101.Unsubscribe(app.Dashboard);
            Check(eq102.GetSubscriptions().Contains(app.Dashboard),
                "Unsubscribing EQ101 affected EQ102");
            Console.WriteLine("PASS: subscriptions are independent per machine");

            Console.WriteLine($"\nResult: {passed}/10 acceptance scenarios passed; extra checks passed.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nFAIL: {ex.Message}");
            Console.WriteLine($"Result: {passed}/10 acceptance scenarios passed before failure.");
            return 1;
        }

        void RunCase(string id, string description, Action test)
        {
            Console.WriteLine($"\n{id} - {description}");
            test();
            passed++;
            Console.WriteLine($"PASS {id}");
        }
    }

    // Capture observer console output for assertions and then replay it.
    private static string Capture(Action action)
    {
        TextWriter original = Console.Out;
        using var writer = new StringWriter();
        Console.SetOut(writer);
        try
        {
            action();
        }
        finally
        {
            Console.SetOut(original);
            original.Write(writer.ToString());
        }
        return writer.ToString();
    }

    private static int Count(string output, string token)
    {
        return output.Split(token, StringSplitOptions.None).Length - 1;
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
