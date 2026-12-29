using FacilityCare.Application;
using FacilityCare.Testing;

namespace FacilityCare;

internal static class Program
{
    private static int Main(string[] args)
    {
        // This branch must run before creating any modules or reading Instance.
        if (args.Length == 1 && args[0] == "--acceptance-tests")
        {
            return AcceptanceTests.Run(Console.Out);
        }

        if (args.Length != 0)
        {
            Console.Error.WriteLine("Usage: dotnet run [-- --acceptance-tests]");
            return 2;
        }

        var menu = new ConsoleMenu(Console.In, Console.Out);
        menu.Run();
        return 0;
    }
}
