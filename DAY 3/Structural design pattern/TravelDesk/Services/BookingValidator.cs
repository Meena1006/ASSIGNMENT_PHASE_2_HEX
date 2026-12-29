using System.Globalization;
using TravelDesk.Models;

namespace TravelDesk.Services;

public static class BookingValidator
{
    public static bool TryValidate(
        BookingInput input, out BookingRequest? request, out string error)
    {
        request = null;

        if (string.IsNullOrWhiteSpace(input.EmployeeId))
        {
            error = "Employee ID is required.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(input.HotelCode))
        {
            error = "Hotel code is required.";
            return false;
        }

        if (!DateOnly.TryParseExact(input.CheckInDate?.Trim(), "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly checkIn))
        {
            error = "Check-in date must be a valid calendar date in yyyy-MM-dd format.";
            return false;
        }

        if (!int.TryParse(input.Nights, NumberStyles.Integer,
                CultureInfo.InvariantCulture, out int nights) ||
            nights < 1 || nights > 30)
        {
            error = "Number of nights must be an integer between 1 and 30.";
            return false;
        }

        // Avoid overflowing DateOnly when calculating check-out.
        if (checkIn.DayNumber > DateOnly.MaxValue.DayNumber - nights)
        {
            error = "Check-out date is outside the supported calendar range.";
            return false;
        }

        string? room = input.RoomType?.Trim();
        if (string.Equals(room, "Standard", StringComparison.OrdinalIgnoreCase))
            room = "Standard";
        else if (string.Equals(room, "Deluxe", StringComparison.OrdinalIgnoreCase))
            room = "Deluxe";
        else
        {
            error = "Room type must be Standard or Deluxe.";
            return false;
        }

        // Validate the written fraction too: 4500.500 has three decimal places.
        string amountText = input.TotalAmount?.Trim() ?? "";
        int decimalPoint = amountText.IndexOf('.');
        if (decimalPoint >= 0 && amountText.Length - decimalPoint - 1 > 2)
        {
            error = "Total amount must have at most two decimal places.";
            return false;
        }

        if (!decimal.TryParse(amountText,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out decimal amount) ||
            amount <= 0m || amount > 100000m)
        {
            error = "Total amount must be positive and at most INR 100,000.";
            return false;
        }

        request = new BookingRequest(
            input.EmployeeId.Trim(),
            input.HotelCode.Trim().ToUpperInvariant(),
            checkIn, nights, room, amount);

        error = "";
        return true;
    }
}
