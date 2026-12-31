namespace ToolLend.Mvc.Models;

public sealed record RentalConfirmationViewModel(
    string EquipmentName,
    string EmployeeName,
    int RentalDays,
    decimal DailyRentalCost,
    decimal TotalRentalCost);
