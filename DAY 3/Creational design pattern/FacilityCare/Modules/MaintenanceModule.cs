using FacilityCare.Configuration;

namespace FacilityCare.Modules;

public sealed class MaintenanceModule
{
    public FacilityConfiguration Configuration { get; } = FacilityConfiguration.Instance;

    // Administrative operations in this console demonstration.
    public bool ChangeVisitorCapacity(int capacity)
    {
        return Configuration.TrySetVisitorCapacity(capacity);
    }

    public void ChangeMaintenanceMode(bool enabled)
    {
        Configuration.SetMaintenanceMode(enabled);
    }

    public void DisplayStatus(TextWriter output)
    {
        output.WriteLine("Maintenance Status");
        output.WriteLine($"Maintenance mode: {(Configuration.IsMaintenanceModeEnabled ? "Enabled" : "Disabled")}");
    }
}
