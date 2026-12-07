using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MedicineRecords.Pages;

public class IndexModel : PageModel
{
    public IActionResult OnGet() => RedirectToPage("/Medicines/Index");
}
