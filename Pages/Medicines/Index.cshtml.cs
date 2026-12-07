using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MedicineRecords.Models;

namespace MedicineRecords.Pages.Medicines;

public class IndexModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public List<Medicine> Medicines { get; private set; } = new();

    public void OnGet()
    {
        Medicines = Filter();
    }

    // Іменований обробник видалення: <form method="post" asp-page-handler="Delete">
    public IActionResult OnPostDelete(int id)
    {
        TempData["Message"] = MedicineStore.Remove(id) ? "Запис видалено." : "Запис не знайдено.";
        return RedirectToPage();
    }

    // Експорт у CSV: /Medicines?handler=Export&search=...
    public IActionResult OnGetExport()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id;Назва;Виробник;Ціна;Термін придатності;Кількість");
        foreach (var m in Filter())
        {
            sb.AppendLine(string.Join(";",
                m.Id,
                Esc(m.Name),
                Esc(m.Manufacturer),
                m.Price.ToString("F2", CultureInfo.InvariantCulture).Replace('.', ','),
                m.ExpiryDate.ToString("dd.MM.yyyy"),
                m.Quantity));
        }

        // UTF-8 з BOM, щоб Excel правильно відкрив кирилицю
        var utf8Bom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        var bytes = utf8Bom.GetPreamble().Concat(utf8Bom.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv; charset=utf-8", "medicines.csv");
    }

    private List<Medicine> Filter()
    {
        var all = MedicineStore.GetAll();
        if (string.IsNullOrWhiteSpace(Search)) return all;
        return all.Where(m => m.Name.Contains(Search.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
    }

    private static string Esc(string s) =>
        s.Contains(';') || s.Contains('"') || s.Contains('\n')
            ? "\"" + s.Replace("\"", "\"\"") + "\""
            : s;
}
