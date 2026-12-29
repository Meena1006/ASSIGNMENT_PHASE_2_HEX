using System.Globalization;
using TravelDesk.Legacy;
using TravelDesk.Models;

namespace TravelDesk.Providers;

// Object Adapter: implements the target interface and wraps the adaptee.
public sealed class LegacyHotelAdapter : IBookingProvider
{
    private readonly LegacyHotelProvider _legacyProvider;

    public LegacyHotelAdapter(LegacyHotelProvider legacyProvider)
    {
        _legacyProvider = legacyProvider;
    }

    public string Name => "Legacy";

    public BookingResponse Book(BookingRequest request)
    {
        // Application validation has already completed.
        DateOnly checkOut = request.CheckInDate.AddDays(request.Nights);
        string arrival = request.CheckInDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        string departure = checkOut.ToString("yyyyMMdd", CultureInfo.InvariantCulture);

        string roomClass = request.RoomType switch
        {
            "Standard" => "STD",
            "Deluxe" => "DLX",
            _ => throw new ArgumentException("Unsupported room type.")
        };

        // Decimal arithmetic is exact for valid INR amounts (maximum two decimals).
        int paise = checked((int)(request.TotalAmount * 100m));

        var legacyRequest = new LegacyRequest(
            request.EmployeeId, request.HotelCode, arrival, departure, roomClass, paise);

        LegacyResponse result = _legacyProvider.Reserve(legacyRequest);

        // Translate supplier-specific fields into the normalized response.
        return result.ResultCode switch
        {
            0 => new BookingResponse(
                true, result.ConfirmationNumber, result.ChargedAmount / 100m,
                "Hotel booking confirmed."),
            1 => BookingResponse.Failure("Hotel is unavailable."),
            2 => BookingResponse.Failure("Invalid provider request."),
            _ => BookingResponse.Failure("Unknown provider response.")
        };
    }
}
