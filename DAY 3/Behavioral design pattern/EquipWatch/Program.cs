using EquipWatch.Application;
using EquipWatch.Tests;

if (args.Length == 1 && args[0] == "--demo")
{
    return AcceptanceDemo.Run();
}

new ConsoleMenu(new AppSetup()).Run();
return 0;
