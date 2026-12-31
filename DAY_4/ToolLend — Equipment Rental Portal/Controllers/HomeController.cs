using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;
using ToolLend.Mvc.Models;

namespace ToolLend.Mvc.Controllers;

public class HomeController : Controller
{
    public IActionResult Index(string? searchTerm)
    {
        ViewBag.ApplicationName = "ToolLend.Mvc";
        ViewData["DepartmentName"] = "Engineering";
        ViewData["SearchTerm"] = searchTerm;

        var equipment = EquipmentCatalog.All.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            equipment = equipment.Where(item => item.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        }

        return View(equipment.ToList());
    }

    public IActionResult Details(int id)
    {
        var equipment = EquipmentCatalog.All.FirstOrDefault(item => item.Id == id);
        return equipment is null ? NotFound() : View(equipment);
    }

    [HttpGet]
    public IActionResult Rent(int? equipmentId)
    {
        if (equipmentId.HasValue && !EquipmentCatalog.All.Any(item => item.Id == equipmentId.Value))
        {
            return NotFound();
        }

        PopulateEquipmentOptions(equipmentId);
        return View(new RentEquipmentViewModel { EquipmentId = equipmentId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Rent(RentEquipmentViewModel model)
    {
        var equipment = model.EquipmentId.HasValue
            ? EquipmentCatalog.All.FirstOrDefault(item => item.Id == model.EquipmentId.Value)
            : null;

        if (model.EquipmentId.HasValue && equipment is null)
        {
            ModelState.AddModelError(nameof(model.EquipmentId), "Select a valid equipment item.");
        }

        if (!ModelState.IsValid)
        {
            PopulateEquipmentOptions(model.EquipmentId);
            return View(model);
        }

        var confirmation = new RentalConfirmationViewModel(
            equipment!.Name,
            model.EmployeeName,
            model.RentalDays,
            equipment.DailyRentalCost,
            equipment.DailyRentalCost * model.RentalDays);

        return View("Confirmation", confirmation);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private void PopulateEquipmentOptions(int? selectedEquipmentId)
    {
        ViewBag.EquipmentOptions = EquipmentCatalog.All.Select(item => new SelectListItem
        {
            Value = item.Id.ToString(),
            Text = $"{item.Name} — ₹{item.DailyRentalCost:N2}/day",
            Selected = item.Id == selectedEquipmentId
        });
    }
}
