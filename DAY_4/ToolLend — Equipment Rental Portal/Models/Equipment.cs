namespace ToolLend.Mvc.Models;

public sealed record Equipment(int Id, string Name, string Category, string Brand, decimal DailyRentalCost);

public static class EquipmentCatalog
{
    public static IReadOnlyList<Equipment> All { get; } = Array.AsReadOnly(
    [
        new Equipment(201, "Digital Multimeter", "Testing", "Fluke", 150m),
        new Equipment(202, "Cordless Drill", "Power Tools", "Bosch", 250m),
        new Equipment(203, "Laser Distance Meter", "Measuring", "Leica", 200m),
        new Equipment(204, "Thermal Imaging Camera", "Testing", "FLIR", 750m),
        new Equipment(205, "Portable Projector", "Presentation", "Epson", 500m)
    ]);
}
