using System.Globalization;
using TravelDesk.Legacy;
using TravelDesk.Models;
using TravelDesk.Providers;
using TravelDesk.Services;

namespace TravelDesk.Tests;

// Package-free acceptance runner, using the same service as the console.
public static class AcceptanceTests
{
    private static BookingInput ValidInput() =>
        new("EMP1001", "H101", "2027-01-15", "2", "Standard", "4500.50");

    public static int Run()
    {
        (string Id, Action Test)[] tests =
        {
            ("A01", A01),
            ("A02", A02),
            ("A03", A03),
            ("A04", A04),
            ("A05", A05),
            ("A06", A06),
            ("A07", A07),
            ("A08", A08),
            ("A09", A09),
            ("A10", A10)
        };

        int passed = 0;
        foreach (var (id, test) in tests)
        {
            try
            {
                test();
                Console.WriteLine($"PASS {id}");
                passed++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FAIL {id}: {ex.Message}");
            }
        }

        Console.WriteLine($"\n{passed}/{tests.Length} acceptance tests passed.");
        return passed == tests.Length ? 0 : 1;
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void RequireSuccess(BookingResponse result, decimal expectedAmount)
    {
        Require(result.Success, "Expected success.");
        Require(!string.IsNullOrWhiteSpace(result.ReservationReference),
            "Reservation reference is missing.");
        Require(result.TotalAmount == expectedAmount, "Normalized amount is incorrect.");
        Require(!string.IsNullOrWhiteSpace(result.Message), "Message is missing.");
    }

    private static void RequireFailure(BookingResponse result, string expectedMessage)
    {
        Require(!result.Success, "Expected failure.");
        Require(result.ReservationReference is null, "Failure must not have a reference.");
        Require(result.TotalAmount == 0m, "Failure amount must be zero.");
        Require(result.Message.Contains(expectedMessage, StringComparison.OrdinalIgnoreCase),
            $"Unexpected failure message: {result.Message}");
    }

    // Read values actually received by the supplier, without altering Reserve's contract.
    private static LegacyRequest Trace(string testId, LegacyHotelProvider supplier)
    {
        LegacyRequest r = supplier.LastRequest
            ?? throw new InvalidOperationException("The legacy provider was not called.");

        var charge = r.Charge.ToString(CultureInfo.InvariantCulture);
        Console.WriteLine($"{testId} diagnostic: customer={r.CustomerReference}, " +
            $"property={r.PropertyReference}, arrival={r.ArrivalDate}, " +
            $"departure={r.DepartureDate}, room={r.RoomClass}, charge={charge} paise");
        return r;
    }

    private static void A01()
    {
        var service = new BookingService();
        var result = service.Book(new InternalHotelProvider(), ValidInput());
        RequireSuccess(result, 4500.50m);
        Require(service.GetHistory().Count == 1, "Missing history entry.");
        Require(service.GetHistory()[0].Provider == "Internal", "Wrong provider in history.");
    }

    private static void A02()
    {
        var service = new BookingService();
        var supplier = new LegacyHotelProvider();
        var result = service.Book(new LegacyHotelAdapter(supplier), ValidInput());
        RequireSuccess(result, 4500.50m);
        var r = Trace("A02", supplier);
        Require(r.CustomerReference == "EMP1001", "Employee ID mapping failed.");
        Require(r.PropertyReference == "H101", "Hotel code mapping failed.");
        Require(r.ArrivalDate == "20270115" && r.DepartureDate == "20270117",
            "Date mapping failed.");
        Require(r.RoomClass == "STD", "Standard mapping failed.");
        Require(r.Charge == 450050, "Paise conversion failed.");
        Require(service.GetHistory().Count == 1, "Missing history entry.");
    }

    private static void A03()
    {
        var service = new BookingService();
        var supplier = new LegacyHotelProvider();
        var result = service.Book(new LegacyHotelAdapter(supplier),
            ValidInput() with { Nights = "1", RoomType = "Deluxe", TotalAmount = "6000.25" });
        RequireSuccess(result, 6000.25m);
        var r = Trace("A03", supplier);
        Require(r.RoomClass == "DLX" && r.Charge == 600025, "Deluxe or paise mapping failed.");
        Require(r.DepartureDate == "20270116", "Checkout date is incorrect.");
        Require(service.GetHistory().Count == 1, "Missing history entry.");
    }

    private static void A04()
    {
        var service = new BookingService();
        var supplier = new LegacyHotelProvider();
        var result = service.Book(new LegacyHotelAdapter(supplier),
            ValidInput() with { HotelCode = "H102" });
        RequireFailure(result, "unavailable");
        Require(supplier.CallCount == 1, "Supplier should be called.");
        Require(service.GetHistory().Count == 0, "Failure must not enter history.");
    }

    private static void A05()
    {
        var service = new BookingService();
        var supplier = new LegacyHotelProvider();
        var result = service.Book(new LegacyHotelAdapter(supplier),
            ValidInput() with { HotelCode = "H999" });
        RequireFailure(result, "invalid provider request");
        Require(supplier.CallCount == 1, "Supplier should be called.");
        Require(service.GetHistory().Count == 0, "Failure must not enter history.");

        // Directly verify the fixed supplier contract also rejects unsupported room codes.
        var raw = supplier.Reserve(new LegacyRequest(
            "EMP1001", "H101", "20270115", "20270117", "XXX", 450050));
        Require(raw.ResultCode == 2 && raw.ConfirmationNumber is null && raw.ChargedAmount == 0,
            "Supplier's invalid-request contract is incorrect.");
    }

    private static void A06()
    {
        CheckRejectedWithoutProvider(
            ValidInput() with { Nights = "0" },
            ValidInput() with { Nights = "31" },
            ValidInput() with { Nights = "abc" },
            ValidInput() with { CheckInDate = "2027-02-30" },
            ValidInput() with { CheckInDate = "15/01/2027" },
            ValidInput() with { CheckInDate = "9999-12-31" });
    }

    private static void A07()
    {
        CheckRejectedWithoutProvider(
            ValidInput() with { RoomType = "Suite" },
            ValidInput() with { TotalAmount = "4500.501" },
            ValidInput() with { TotalAmount = "4500.500" },
            ValidInput() with { TotalAmount = "0" },
            ValidInput() with { TotalAmount = "-10" },
            ValidInput() with { TotalAmount = "100000.01" },
            ValidInput() with { TotalAmount = "abc" },
            ValidInput() with { EmployeeId = " " },
            ValidInput() with { HotelCode = "" });
    }

    private static void CheckRejectedWithoutProvider(params BookingInput[] inputs)
    {
        var service = new BookingService();
        var supplier = new LegacyHotelProvider();
        var adapter = new LegacyHotelAdapter(supplier);
        var spy = new CountingProvider();

        foreach (BookingInput input in inputs)
        {
            RequireFailure(service.Book(adapter, input), "validation error");
            RequireFailure(service.Book(spy, input), "validation error");
        }

        Require(supplier.CallCount == 0 && spy.CallCount == 0,
            "Validation must prevent provider calls.");
        Require(service.GetHistory().Count == 0, "Validation failures must not enter history.");
    }

    private static void A08()
    {
        var service = new BookingService();
        var supplier = new LegacyHotelProvider();
        var result = service.Book(new LegacyHotelAdapter(supplier),
            ValidInput() with { CheckInDate = "2027-01-31" });
        RequireSuccess(result, 4500.50m);
        var r = Trace("A08", supplier);
        Require(r.ArrivalDate == "20270131" && r.DepartureDate == "20270202",
            "Month rollover failed.");
    }

    private static void A09()
    {
        var service = new BookingService();
        IBookingProvider[] providers =
        {
            new InternalHotelProvider(),
            new LegacyHotelAdapter(new LegacyHotelProvider())
        };

        foreach (var provider in providers)
        {
            // Same call and response contract for both providers.
            var response = service.Book(provider, ValidInput());
            RequireSuccess(response, 4500.50m);
        }

        Require(service.GetHistory().Count == 2, "Expected two successful bookings.");
        Require(service.GetHistory()[0].Provider == "Internal" &&
            service.GetHistory()[1].Provider == "Legacy", "Provider switching failed.");
    }

    private static void A10()
    {
        var service = new BookingService();
        var internalProvider = new InternalHotelProvider();
        var adapter = new LegacyHotelAdapter(new LegacyHotelProvider());

        BookingResponse first = service.Book(internalProvider, ValidInput());
        service.Book(adapter, ValidInput() with { HotelCode = "H102" });
        service.Book(adapter, ValidInput() with { HotelCode = "H999" });
        service.Book(adapter, ValidInput() with { Nights = "0" });
        BookingResponse last = service.Book(adapter, ValidInput() with { TotalAmount = "100000.00" });

        var history = service.GetHistory();
        Require(history.Count == 2, "History must contain successful bookings only.");
        Require(history.All(h => h.Response.Success), "A failed booking was recorded.");
        Require(history[0].Provider == "Internal" && history[0].Response == first,
            "First normalized response was not stored.");
        Require(history[1].Provider == "Legacy" && history[1].Response == last,
            "Second normalized response was not stored.");
        Require(history[1].Request.EmployeeId == "EMP1001" &&
            history[1].Request.TotalAmount == 100000m &&
            history[1].Response.TotalAmount == 100000m,
            "Booking details or maximum amount were not preserved.");
    }

    private sealed class CountingProvider : IBookingProvider
    {
        public string Name => "Test spy";
        public int CallCount { get; private set; }

        public BookingResponse Book(BookingRequest request)
        {
            CallCount++;
            return new BookingResponse(true, "TEST", request.TotalAmount, "Confirmed.");
        }
    }
}
