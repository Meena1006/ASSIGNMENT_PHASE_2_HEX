namespace TravelDesk.Models;

public sealed record BookingHistoryEntry(
    string Provider,
    BookingRequest Request,
    BookingResponse Response);
