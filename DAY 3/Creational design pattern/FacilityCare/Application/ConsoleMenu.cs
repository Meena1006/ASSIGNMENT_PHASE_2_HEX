using FacilityCare.Modules;
using FacilityCare.Testing;

namespace FacilityCare.Application;

public sealed class ConsoleMenu
{
    private readonly TextReader _input;
    private readonly TextWriter _output;

    // These modules independently retrieve the same configuration instance.
    private readonly VisitorManagementModule _visitor = new();
    private readonly MaintenanceModule _maintenance = new();
    private readonly SecurityModule _security = new();

    public ConsoleMenu(TextReader input, TextWriter output)
    {
        _input = input;
        _output = output;
    }

    public void Run()
    {
        _output.WriteLine("Welcome to FacilityCare");
        _output.WriteLine("Administrative demo menu");

        while (true)
        {
            DisplayMenu();
            string? choice = _input.ReadLine();

            // Exit cleanly if redirected input ends or the user sends EOF.
            if (choice is null)
            {
                _output.WriteLine("Input ended. Exiting FacilityCare.");
                return;
            }

            switch (choice.Trim())
            {
                case "1":
                    _maintenance.Configuration.Display(_output);
                    break;
                case "2":
                    ChangeCapacity();
                    break;
                case "3":
                    ChangeMaintenanceMode();
                    break;
                case "4":
                    _visitor.DisplayStatus(_output);
                    break;
                case "5":
                    _security.DisplayStatus(_output);
                    break;
                case "6":
                    VerifyIdentity();
                    break;
                case "7":
                    _output.WriteLine("Exiting FacilityCare. Goodbye!");
                    return;
                default:
                    _output.WriteLine("Invalid menu option. Enter a number from 1 to 7.");
                    break;
            }

            _output.WriteLine();
        }
    }

    private void DisplayMenu()
    {
        _output.WriteLine();
        _output.WriteLine("===== FacilityCare Menu =====");
        _output.WriteLine("1. Display facility configuration");
        _output.WriteLine("2. Change maximum visitor capacity");
        _output.WriteLine("3. Enable or disable maintenance mode");
        _output.WriteLine("4. Display visitor management status");
        _output.WriteLine("5. Display security status");
        _output.WriteLine("6. Verify shared instance identity");
        _output.WriteLine("7. Exit");
        _output.Write("Enter your choice: ");
    }

    private void ChangeCapacity()
    {
        _output.Write("Enter new visitor capacity (1-500): ");
        string? value = _input.ReadLine();

        if (!int.TryParse(value, out int capacity) ||
            !_maintenance.ChangeVisitorCapacity(capacity))
        {
            _output.WriteLine("Invalid capacity. Enter a whole number from 1 to 500. Existing capacity is unchanged.");
            return;
        }

        _output.WriteLine($"Visitor capacity updated to {capacity}.");
    }

    private void ChangeMaintenanceMode()
    {
        _maintenance.DisplayStatus(_output);
        _output.Write("Enter 1 to enable or 0 to disable: ");

        switch (_input.ReadLine()?.Trim())
        {
            case "1":
                _maintenance.ChangeMaintenanceMode(true);
                break;
            case "0":
                _maintenance.ChangeMaintenanceMode(false);
                break;
            default:
                _output.WriteLine("Invalid maintenance option. Existing status is unchanged.");
                return;
        }

        _maintenance.DisplayStatus(_output);
    }

    private void VerifyIdentity()
    {
        bool same = SingletonVerification.ModulesShareInstance(
            _visitor, _maintenance, _security);

        _output.WriteLine($"All three modules share the same instance: {same}");

        var references = SingletonVerification.RequestConcurrently(20);
        bool allMatch = SingletonVerification.AllReferencesMatch(references)
            && ReferenceEquals(references[0], _visitor.Configuration);

        _output.WriteLine($"All 20 concurrent requests share the same instance: {allMatch}");
        _output.WriteLine("This menu test checks an already initialized instance.");
        _output.WriteLine("To test concurrent first access, exit and run: dotnet run -- --acceptance-tests");
    }
}
