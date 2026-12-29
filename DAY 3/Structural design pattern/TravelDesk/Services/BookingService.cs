using TravelDesk.Models;
using TravelDesk.Providers;

namespace TravelDesk.Services;

// Shared workflow. No reference to LegacyRequest, LegacyResponse,
// legacy codes, date strings or paise.
public sealed class BookingService
{
    private readonly List<BookingHistoryEntry> _history = new();

    public BookingResponse Book(IBookingProvider provider, BookingInput input)
    {
        if (!BookingValidator.TryValidate(input, out var request, out string error))
        {
            return BookingResponse.Failure($"Validation error: {error}");
        }

        // Interface-based polymorphism chooses the provider implementation.
        BookingResponse response = provider.Book(request!);

        if (response.Success)
        {
            _history.Add(new BookingHistoryEntry(provider.Name, request!, response));
        }

        return response;
    }

    public IReadOnlyList<BookingHistoryEntry> GetHistory() => _history.AsReadOnly();
}
