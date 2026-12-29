using FacilityCare.Configuration;

namespace FacilityCare.Modules;

public sealed class SecurityModule
{
    public FacilityConfiguration Configuration { get; } = FacilityConfiguration.Instance;

    public void DisplayStatus(TextWriter output)
    {
        output.WriteLine("Security Status");
        output.WriteLine($"Facility name: {Configuration.FacilityName}");
        output.WriteLine($"Security desk extension: {Configuration.SecurityDeskExtension}");
        output.WriteLine($"Maintenance mode: {(Configuration.IsMaintenanceModeEnabled ? "Enabled" : "Disabled")}");
    }
}
