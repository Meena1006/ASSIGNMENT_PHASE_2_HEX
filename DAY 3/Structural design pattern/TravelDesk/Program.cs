using TravelDesk.Legacy;
using TravelDesk.Providers;
using TravelDesk.Services;
using TravelDesk.Tests;

namespace TravelDesk;

public static class Program
{
    public static int Main(string[] args)
    {
        if (args.Length == 1 && args[0] == "--test")
            return AcceptanceTests.Run();

        var internalProvider = new InternalHotelProvider();
        var legacyProvider = new LegacyHotelAdapter(new LegacyHotelProvider());
        var service = new BookingService();

        new BookingConsole(service, internalProvider, legacyProvider).Run();
        return 0;
    }
}
