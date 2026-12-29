using TravelDesk.Models;

namespace TravelDesk.Providers;

// The existing provider already implements the TravelDesk contract.
public sealed class InternalHotelProvider : IBookingProvider
{
    public string Name => "Internal";

    public BookingResponse Book(BookingRequest request)
    {
        return new BookingResponse(
            true,
            $"INT-{Guid.NewGuid():N}",
            request.TotalAmount,
            "Hotel booking confirmed.");
    }
}
