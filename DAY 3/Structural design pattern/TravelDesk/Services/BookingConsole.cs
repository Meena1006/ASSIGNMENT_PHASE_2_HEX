using System.Globalization;
using TravelDesk.Models;
using TravelDesk.Providers;

namespace TravelDesk.Services;

// Console / composition layer: provider selection only.
public sealed class BookingConsole
{
    private readonly BookingService _service;
    private readonly IBookingProvider _internalProvider;
    private readonly IBookingProvider _legacyProvider;

    public BookingConsole(BookingService service, IBookingProvider internalProvider,
        IBookingProvider legacyProvider)
    {
        _service = service;
        _internalProvider = internalProvider;
        _legacyProvider = legacyProvider;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n=== TravelDesk ===");
            Console.WriteLine("1. Book hotel (Internal provider)");
            Console.WriteLine("2. Book hotel (Legacy provider)");
            Console.WriteLine("3. Display booking history");
            Console.WriteLine("4. Exit");
            Console.Write("Select an option: ");

            string? choice = Console.ReadLine();
            switch (choice?.Trim())
            {
                case "1": BookHotel(_internalProvider); break;
                case "2": BookHotel(_legacyProvider); break;
                case "3": DisplayHistory(); break;
                case "4":
                case null: return;
                default: Console.WriteLine("Invalid option."); break;
            }
        }
    }

    private void BookHotel(IBookingProvider provider)
    {
        // One method for both providers.
        Console.WriteLine($"\nProvider: {provider.Name}");
        var input = new BookingInput(
            Read("Employee ID: "),
            Read("Hotel code: "),
            Read("Check-in date (yyyy-MM-dd): "),
            Read("Number of nights (1-30): "),
            Read("Room type (Standard/Deluxe): "),
            Read("Total amount (INR): "));

        BookingResponse response = _service.Book(provider, input);
        DisplayResult(response);
    }

    private void DisplayHistory()
    {
        var history = _service.GetHistory();
        Console.WriteLine("\n=== Successful booking history ===");

        if (history.Count == 0)
        {
            Console.WriteLine("No successful bookings.");
            return;
        }

        foreach (var entry in history)
        {
            BookingRequest r = entry.Request;
            Console.WriteLine($"\nProvider: {entry.Provider}");
            Console.WriteLine($"Employee ID: {r.EmployeeId}");
            Console.WriteLine($"Hotel code: {r.HotelCode}");
            Console.WriteLine($"Check-in: {r.CheckInDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Nights: {r.Nights}");
            Console.WriteLine($"Room type: {r.RoomType}");
            Console.WriteLine($"Requested total: INR {FormatMoney(r.TotalAmount)}");
            DisplayResult(entry.Response);
        }
    }

    private static string Read(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }

    private static string FormatMoney(decimal amount) =>
        amount.ToString("F2", CultureInfo.InvariantCulture);

    private static void DisplayResult(BookingResponse response)
    {
        Console.WriteLine($"Status: {(response.Success ? "Success" : "Failure")}");
        Console.WriteLine($"Reservation reference: {response.ReservationReference ?? "N/A"}");
        Console.WriteLine($"Total amount: INR {FormatMoney(response.TotalAmount)}");
        Console.WriteLine($"Message: {response.Message}");
    }
}
