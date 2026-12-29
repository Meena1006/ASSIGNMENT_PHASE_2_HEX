using FacilityCare.Configuration;

namespace FacilityCare.Modules;

public sealed class VisitorManagementModule
{
    // Obtain the Singleton independently; no configuration copy is created.
    public FacilityConfiguration Configuration { get; } = FacilityConfiguration.Instance;

    public bool IsRegistrationAvailable => !Configuration.IsMaintenanceModeEnabled;

    public void DisplayStatus(TextWriter output)
    {
        output.WriteLine("Visitor Management Status");
        output.WriteLine($"Maximum visitor capacity: {Configuration.MaxVisitorCapacity}");
        output.WriteLine($"New visitor registration: {(IsRegistrationAvailable ? "Available" : "Unavailable")}");
    }
}
