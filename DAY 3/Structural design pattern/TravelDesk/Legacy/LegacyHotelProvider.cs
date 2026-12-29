using System.Globalization;

namespace TravelDesk.Legacy;

// Adaptee: simulated external supplier. This class never references
// TravelDesk's request, response or target interface.
public sealed class LegacyHotelProvider
{
    // Internal diagnostics only. They are not part of the public contract.
    internal LegacyRequest? LastRequest { get; private set; }
    internal int CallCount { get; private set; }

    // Fixed external operation.
    public LegacyResponse Reserve(LegacyRequest request)
    {
        LastRequest = request;
        CallCount++;

        // Invalid supplier input returns code 2.
        if (string.IsNullOrWhiteSpace(request.CustomerReference) ||
            (request.PropertyReference != "H101" && request.PropertyReference != "H102") ||
            (request.RoomClass != "STD" && request.RoomClass != "DLX") ||
            request.Charge <= 0 ||
            !DateOnly.TryParseExact(request.ArrivalDate, "yyyyMMdd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var arrival) ||
            !DateOnly.TryParseExact(request.DepartureDate, "yyyyMMdd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var departure) ||
            departure <= arrival)
        {
            return new LegacyResponse(2, null, 0);
        }

        // H102 is valid, but not available.
        if (request.PropertyReference == "H102")
        {
            return new LegacyResponse(1, null, 0);
        }

        return new LegacyResponse(
            0,
            $"LEG-{Guid.NewGuid():N}",
            request.Charge);
    }
}
