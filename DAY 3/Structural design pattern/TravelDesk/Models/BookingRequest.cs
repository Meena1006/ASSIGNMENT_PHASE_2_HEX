namespace TravelDesk.Models;

// The application's normalized request, independent of any supplier.
public sealed record BookingRequest(
    string EmployeeId,
    string HotelCode,
    DateOnly CheckInDate,
    int Nights,
    string RoomType,
    decimal TotalAmount);
