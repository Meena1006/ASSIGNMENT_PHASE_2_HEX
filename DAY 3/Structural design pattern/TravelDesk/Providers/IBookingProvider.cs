using TravelDesk.Models;

namespace TravelDesk.Providers;

// Target interface: both providers must implement this contract.
public interface IBookingProvider
{
    string Name { get; }
    BookingResponse Book(BookingRequest request);
}
