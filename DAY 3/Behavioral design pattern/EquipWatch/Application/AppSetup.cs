using EquipWatch.Interfaces;
using EquipWatch.Observers;
using EquipWatch.Services;

namespace EquipWatch.Application;

// Composition root: creates the observer instances and initial subscriptions.
public sealed class AppSetup
{
    public EquipmentMonitoringService Monitoring { get; } = new();
    public MaintenanceObserver Maintenance { get; } = new();
    public DashboardObserver Dashboard { get; } = new();
    public AuditObserver Audit { get; } = new();
    public SafetyObserver Safety { get; } = new();
    public IReadOnlyList<IEquipmentObserver> Observers { get; }

    public AppSetup()
    {
        Observers = new IEquipmentObserver[] { Maintenance, Dashboard, Audit, Safety };

        var eq101 = Monitoring.GetEquipment("EQ101");
        eq101.Subscribe(Maintenance);
        eq101.Subscribe(Dashboard);
        eq101.Subscribe(Audit);

        Monitoring.GetEquipment("EQ102").Subscribe(Dashboard);
    }
}
