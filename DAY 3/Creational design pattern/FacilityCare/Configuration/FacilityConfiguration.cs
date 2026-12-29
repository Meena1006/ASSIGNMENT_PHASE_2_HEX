using System.Threading;

namespace FacilityCare.Configuration;

/// <summary>
/// The one in-memory configuration object shared within this process.
/// </summary>
public sealed class FacilityConfiguration
{
    // Lazy initialization creates the object only when Instance is first accessed.
    // Only one thread may execute the factory, and all callers receive its result.
    private static readonly Lazy<FacilityConfiguration> SharedInstance =
        new(() => new FacilityConfiguration(),
            LazyThreadSafetyMode.ExecutionAndPublication);

    public static FacilityConfiguration Instance => SharedInstance.Value;

    // A private constructor prevents callers from using new FacilityConfiguration().
    private FacilityConfiguration()
    {
        FacilityName = "Harmony Business Park";
        MaxVisitorCapacity = 150;
        IsMaintenanceModeEnabled = false;
        SecurityDeskExtension = 101;
    }

    public string FacilityName { get; }
    public int MaxVisitorCapacity { get; private set; }
    public bool IsMaintenanceModeEnabled { get; private set; }
    public int SecurityDeskExtension { get; }

    public bool TrySetVisitorCapacity(int capacity)
    {
        // Validate before assigning, preserving the previous value on failure.
        if (capacity < 1 || capacity > 500)
            return false;

        MaxVisitorCapacity = capacity;
        return true;
    }

    public void SetMaintenanceMode(bool enabled)
    {
        IsMaintenanceModeEnabled = enabled;
    }

    public void Display(TextWriter output)
    {
        output.WriteLine("Facility Configuration");
        output.WriteLine($"Facility name: {FacilityName}");
        output.WriteLine($"Maximum visitor capacity: {MaxVisitorCapacity}");
        output.WriteLine($"Maintenance mode: {(IsMaintenanceModeEnabled ? "Enabled" : "Disabled")}");
        output.WriteLine($"Security desk extension: {SecurityDeskExtension}");
    }
}
