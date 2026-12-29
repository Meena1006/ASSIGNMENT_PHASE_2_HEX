namespace TravelDesk.Models;

public sealed record BookingResponse(
    bool Success,
    string? ReservationReference,
    decimal TotalAmount,
    string Message)
{
    public static BookingResponse Failure(string message) =>
        new(false, null, 0m, message);
}
