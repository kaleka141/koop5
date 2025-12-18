using System.Collections.Generic;
using System.Linq;

namespace WarehouseSystem;

public class Warehouse
{
    private int _id;
    private string _type;
    private double _capacity;
    private string _address;
    private List<Product> _products;

    public int Id => _id;
    public string Type => _type;
    public double Capacity => _capacity;
    public string Address => _address;
    public IReadOnlyList<Product> Products => _products.AsReadOnly();

    public double UsedVolume => _products.Sum(p => p.VolumePerUnit);
    public double FreeVolume => _capacity - UsedVolume;

    // Создание склада
    public Warehouse(int id, string type, double capacity, string address)
    {
        _id = id;
        _type = type ?? throw new ArgumentNullException(nameof(type));
        _capacity = capacity;
        _address = address ?? throw new ArgumentNullException(nameof(address));
        _products = new List<Product>();
    }

    // Редактирование склада
    public void Edit(string type, double capacity, string address)
    {
        _type = type ?? throw new ArgumentNullException(nameof(type));
        _capacity = capacity;
        _address = address ?? throw new ArgumentNullException(nameof(address));
    }

    // Вывод информации о складе
    public void DisplayInfo()
    {
        Console.WriteLine($"Склад [ID={_id}] (тип: {_type}) — {_address}");
        Console.WriteLine($"Объём: {_capacity} м³ | Занято: {UsedVolume:F1} м³");
        Console.WriteLine($"Товаров: {_products.Count}");
        foreach (var p in _products)
            Console.WriteLine($"  • {p.Name} ({p.VolumePerUnit} м³, срок: {p.DaysUntilExpiry} дн.)");
        Console.WriteLine(new string('-', 40));
    }

    // Вспомогательные методы
    public bool TryAdd(Product product)
    {
        if (FreeVolume >= product.VolumePerUnit)
        {
            _products.Add(product);
            return true;
        }
        return false;
    }

    public Product? Remove(int productId)
    {
        var product = _products.FirstOrDefault(p => p.Id == productId);
        if (product != null)
            _products.Remove(product);
        return product;
    }

    // Подсчёт стоимости на складе
    public double CalculateTotalValue()
    {
        return _products.Sum(p => p.PricePerUnit);
    }
}