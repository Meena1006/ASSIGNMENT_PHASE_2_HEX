namespace TravelDesk.Models;

// Raw console input. Validate it before creating a typed request.
public sealed record BookingInput(
    string EmployeeId,
    string HotelCode,
    string CheckInDate,
    string Nights,
    string RoomType,
    string TotalAmount);
