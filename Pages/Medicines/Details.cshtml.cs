using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MedicineRecords.Models;

namespace MedicineRecords.Pages.Medicines;

public class DetailsModel : PageModel
{
    public Medicine Medicine { get; private set; } = default!;

    public IActionResult OnGet(int id)
    {
        var m = MedicineStore.Find(id);
        if (m == null) return NotFound();
        Medicine = m;
        return Page();
    }

    // Іменований обробник варіанта: підвищити ціну на 10 %
    public IActionResult OnPostPriceUp(int id)
    {
        var m = MedicineStore.Find(id);
        if (m == null) return NotFound();

        m.Price = Math.Round(m.Price * 1.10m, 2);
        TempData["Message"] = $"Ціну «{m.Name}» підвищено на 10 %. Нова ціна: {m.Price:F2} грн.";

        return RedirectToPage(new { id });   // перенаправлення на ту саму сторінку з параметром
    }
}
