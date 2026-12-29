using FacilityCare.Application;
using FacilityCare.Configuration;
using FacilityCare.Modules;

namespace FacilityCare.Testing;

/// <summary>
/// Dependency-free acceptance runner. Run in a fresh process with
/// dotnet run -- --acceptance-tests.
/// </summary>
internal static class AcceptanceTests
{
    public static int Run(TextWriter output)
    {
        int passed = 0;
        int failed = 0;

        output.WriteLine("FacilityCare - Acceptance Test Results");
        output.WriteLine($"Run at (UTC): {DateTimeOffset.UtcNow:O}");
        output.WriteLine($"Runtime: {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}");
        output.WriteLine($"Process ID: {Environment.ProcessId}");
        output.WriteLine("S07 runs first, before any module is constructed or Instance is accessed.");
        output.WriteLine();

        void Check(string id, string description, Func<(bool Passed, string Evidence)> test)
        {
            output.WriteLine($"=== {id}: {description} ===");
            try
            {
                var result = test();
                output.WriteLine(result.Evidence);
                output.WriteLine($"RESULT: {(result.Passed ? "PASS" : "FAIL")}");
                if (result.Passed) passed++;
                else failed++;
            }
            catch (Exception exception)
            {
                failed++;
                output.WriteLine($"Exception: {exception}");
                output.WriteLine("RESULT: FAIL");
            }
            output.WriteLine();
        }

        Check("S07", "Concurrent first access from 20 tasks", () =>
        {
            // This is deliberately the first code path that retrieves Instance.
            FacilityConfiguration[] references = SingletonVerification.RequestConcurrently(20);
            int matching = references.Count(item => ReferenceEquals(references[0], item));
            bool same = SingletonVerification.AllReferencesMatch(references);
            bool correct = references.Length == 20 && same;
            return (correct,
                $"Requests returned: {references.Length}\n" +
                $"References matching the first object: {matching}\n" +
                $"All references identify the same object: {same}");
        });

        Check("S01", "Display initial configuration", () =>
        {
            string transcript = RunMenu("1", "7");
            return (ContainsAll(transcript,
                "Facility name: Harmony Business Park",
                "Maximum visitor capacity: 150",
                "Maintenance mode: Disabled",
                "Security desk extension: 101"), transcript);
        });

        Check("S02", "Independently obtain configuration from modules", () =>
        {
            var visitor = new VisitorManagementModule();
            var maintenance = new MaintenanceModule();
            var security = new SecurityModule();

            bool vm = ReferenceEquals(visitor.Configuration, maintenance.Configuration);
            bool vs = ReferenceEquals(visitor.Configuration, security.Configuration);
            bool ms = ReferenceEquals(maintenance.Configuration, security.Configuration);

            return (vm && vs && ms && SingletonVerification.ModulesShareInstance(visitor, maintenance, security),
                $"ReferenceEquals(visitor, maintenance): {vm}\n" +
                $"ReferenceEquals(visitor, security): {vs}\n" +
                $"ReferenceEquals(maintenance, security): {ms}");
        });

        Check("S03", "Change capacity through administration", () =>
        {
            string transcript = RunMenu("2", "200", "4", "7");
            return (ContainsAll(transcript,
                "Visitor capacity updated to 200.",
                "Visitor Management Status",
                "Maximum visitor capacity: 200") &&
                FacilityConfiguration.Instance.MaxVisitorCapacity == 200, transcript);
        });

        Check("S04", "Enable maintenance mode", () =>
        {
            string transcript = RunMenu("3", "1", "4", "5", "7");
            string securityStatus = GetSection(transcript, "Security Status");
            return (FacilityConfiguration.Instance.IsMaintenanceModeEnabled &&
                ContainsAll(transcript, "New visitor registration: Unavailable") &&
                securityStatus.Contains("Maintenance mode: Enabled"), transcript);
        });

        Check("S05", "Disable maintenance mode", () =>
        {
            string transcript = RunMenu("3", "0", "4", "5", "7");
            string securityStatus = GetSection(transcript, "Security Status");
            return (!FacilityConfiguration.Instance.IsMaintenanceModeEnabled &&
                ContainsAll(transcript, "New visitor registration: Available") &&
                securityStatus.Contains("Maintenance mode: Disabled"), transcript);
        });

        Check("S06", "Reject both invalid capacity boundaries", () =>
        {
            int before = FacilityConfiguration.Instance.MaxVisitorCapacity;
            string first = RunMenu("2", "0", "4", "7");
            int afterZero = FacilityConfiguration.Instance.MaxVisitorCapacity;

            string second = RunMenu("2", "501", "4", "7");
            int after501 = FacilityConfiguration.Instance.MaxVisitorCapacity;

            const string rejection = "Invalid capacity. Enter a whole number from 1 to 500. Existing capacity is unchanged.";
            bool valid = before == 200 && afterZero == before && after501 == before
                && ContainsAll(first, rejection, $"Maximum visitor capacity: {before}")
                && ContainsAll(second, rejection, $"Maximum visitor capacity: {before}");

            return (valid, $"Before invalid changes: {before}\n" +
                $"After attempting 0: {afterZero}\nAfter attempting 501: {after501}\n" +
                "--- Input 0 transcript ---\n" + first +
                "--- Input 501 transcript ---\n" + second);
        });

        Check("S08", "Reject invalid menu option and remain running", () =>
        {
            string transcript = RunMenu("99", "1", "7");
            int invalidPosition = transcript.IndexOf("Invalid menu option.", StringComparison.Ordinal);
            int configurationPosition = transcript.IndexOf("Facility Configuration", StringComparison.Ordinal);
            int exitPosition = transcript.IndexOf("Exiting FacilityCare. Goodbye!", StringComparison.Ordinal);

            return (invalidPosition >= 0 && configurationPosition > invalidPosition &&
                exitPosition > configurationPosition, transcript);
        });

        output.WriteLine($"SUMMARY: {passed}/8 passed; {failed}/8 failed.");
        return failed == 0 ? 0 : 1;
    }

    private static string RunMenu(params string[] inputLines)
    {
        using var input = new StringReader(string.Join(Environment.NewLine, inputLines));
        using var output = new StringWriter();
        var menu = new ConsoleMenu(input, output);
        menu.Run();
        return output.ToString();
    }

    private static bool ContainsAll(string text, params string[] fragments)
    {
        return fragments.All(fragment => text.Contains(fragment, StringComparison.Ordinal));
    }

    private static string GetSection(string transcript, string heading)
    {
        int start = transcript.IndexOf(heading, StringComparison.Ordinal);
        if (start < 0) return string.Empty;
        int end = transcript.IndexOf("===== FacilityCare Menu =====", start, StringComparison.Ordinal);
        return end < 0 ? transcript[start..] : transcript[start..end];
    }
}
