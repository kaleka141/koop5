namespace WarehouseSystem;

public class Product
{
    private int _id;
    private int _supplierId;
    private string _name;
    private double _volumePerUnit;
    private double _pricePerUnit;
    private int _daysUntilExpiry;

    public int Id => _id;
    public int SupplierId { get => _supplierId; set => _supplierId = value; }
    public string Name { get => _name; set => _name = value; }
    public double VolumePerUnit => _volumePerUnit;
    public double PricePerUnit => _pricePerUnit;
    public int DaysUntilExpiry { get => _daysUntilExpiry; set => _daysUntilExpiry = value; }

    // Создание товара
    public Product(int id, int supplierId, string name, double volumePerUnit, double pricePerUnit, int daysUntilExpiry)
    {
        _id = id;
        _supplierId = supplierId;
        _name = name ?? throw new ArgumentNullException(nameof(name));
        _volumePerUnit = volumePerUnit;
        _pricePerUnit = pricePerUnit;
        _daysUntilExpiry = daysUntilExpiry;
    }

    // Изменение товара
    public void Edit(int supplierId, string name, double volumePerUnit, double pricePerUnit, int daysUntilExpiry)
    {
        _supplierId = supplierId;
        _name = name ?? throw new ArgumentNullException(nameof(name));
        _volumePerUnit = volumePerUnit;
        _pricePerUnit = pricePerUnit;
        _daysUntilExpiry = daysUntilExpiry;
    }

    // Вывод информации
    public void DisplayInfo()
    {
        Console.WriteLine($"Товар [ID={_id}] «{_name}»: объем/ед={_volumePerUnit} м³, цена/ед={_pricePerUnit:C}, дней до окончания срока={_daysUntilExpiry}");
    }

    // Удаление
    public void Delete()
    {
        Console.WriteLine($"Товар «{_name}» (ID={_id}) удалён.");
    }
}