namespace MedicineRecords.Models;

public class Medicine
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Manufacturer { get; set; } = "";
    public decimal Price { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int Quantity { get; set; }
}
