namespace MedicineRecords.Models;

/// <summary>Статичне сховище в пам'яті (замість БД).</summary>
public static class MedicineStore
{
    private static readonly object _lock = new();
    private static readonly List<Medicine> _items = new()
    {
        new() { Id = 1, Name = "Парацетамол",  Manufacturer = "Дарниця",   Price = 45.50m,  ExpiryDate = new DateTime(2027, 5, 1),  Quantity = 120 },
        new() { Id = 2, Name = "Ібупрофен",    Manufacturer = "Фармак",    Price = 78.00m,  ExpiryDate = new DateTime(2027, 9, 15), Quantity = 80 },
        new() { Id = 3, Name = "Амоксицилін",  Manufacturer = "Київмедпрепарат", Price = 132.40m, ExpiryDate = new DateTime(2026, 12, 20), Quantity = 35 },
        new() { Id = 4, Name = "Цетиризин",    Manufacturer = "Здоров'я",  Price = 96.90m,  ExpiryDate = new DateTime(2028, 2, 10), Quantity = 60 },
        new() { Id = 5, Name = "Омепразол",    Manufacturer = "Артеріум",  Price = 110.00m, ExpiryDate = new DateTime(2027, 11, 30), Quantity = 50 },
    };
    private static int _nextId = 6;

    public static List<Medicine> GetAll()
    {
        lock (_lock) return _items.ToList();
    }

    public static Medicine? Find(int id)
    {
        lock (_lock) return _items.FirstOrDefault(m => m.Id == id);
    }

    public static void Add(Medicine m)
    {
        lock (_lock)
        {
            m.Id = _nextId++;
            _items.Add(m);
        }
    }

    public static bool Remove(int id)
    {
        lock (_lock)
        {
            var m = _items.FirstOrDefault(x => x.Id == id);
            return m != null && _items.Remove(m);
        }
    }
}
