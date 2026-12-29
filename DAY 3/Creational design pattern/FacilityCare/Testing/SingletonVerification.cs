using FacilityCare.Configuration;
using FacilityCare.Modules;

namespace FacilityCare.Testing;

internal static class SingletonVerification
{
    public static bool ModulesShareInstance(
        VisitorManagementModule visitor,
        MaintenanceModule maintenance,
        SecurityModule security)
    {
        return ReferenceEquals(visitor.Configuration, maintenance.Configuration)
            && ReferenceEquals(visitor.Configuration, security.Configuration)
            && ReferenceEquals(visitor.Configuration, FacilityConfiguration.Instance);
    }

    // All workers wait at a gate. No worker can ask for Instance until the
    // coordinator has confirmed that every worker is ready.
    public static FacilityConfiguration[] RequestConcurrently(int workerCount = 20)
    {
        if (workerCount < 1)
            throw new ArgumentOutOfRangeException(nameof(workerCount));

        using var ready = new CountdownEvent(workerCount);
        using var start = new ManualResetEventSlim(false);

        var tasks = new Task<FacilityConfiguration>[workerCount];

        for (int i = 0; i < workerCount; i++)
        {
            // LongRunning gives each blocked worker a dedicated thread with
            // TaskScheduler.Default, rather than starving the thread pool.
            tasks[i] = Task.Factory.StartNew(
                () =>
                {
                    ready.Signal();
                    start.Wait();
                    return FacilityConfiguration.Instance;
                },
                CancellationToken.None,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default);
        }

        ready.Wait();
        start.Set();

        // Wait for every request to finish before disposing synchronization objects.
        return Task.WhenAll(tasks).GetAwaiter().GetResult();
    }

    public static bool AllReferencesMatch(FacilityConfiguration[] references)
    {
        return references.Length > 0
            && references.All(config => ReferenceEquals(references[0], config));
    }
}
