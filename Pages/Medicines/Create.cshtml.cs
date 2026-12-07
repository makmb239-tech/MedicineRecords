using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MedicineRecords.Models;

namespace MedicineRecords.Pages.Medicines;

public class CreateModel : PageModel
{
    [BindProperty]
    public Medicine Medicine { get; set; } = new() { ExpiryDate = DateTime.Today.AddYears(2), Quantity = 1 };

    public void OnGet() { }

    public IActionResult OnPost()
    {
        // Обов'язкова перевірка варіанта: Name не порожнє
        if (string.IsNullOrWhiteSpace(Medicine.Name))
        {
            ModelState.AddModelError("Medicine.Name", "Вкажіть назву препарату.");
        }

        if (!ModelState.IsValid)
        {
            return Page();                       // показуємо форму повторно з помилкою
        }

        MedicineStore.Add(Medicine);
        TempData["Message"] = $"Препарат «{Medicine.Name}» додано.";
        return RedirectToPage("Index");          // Post-Redirect-Get
    }
}
