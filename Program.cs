using WarehouseSystem;
using System.Linq;

class Program
{
    static void Main()
    {
        // === СОЗДАНИЕ СКЛАДОВ ===
        var warehouses = new List<Warehouse>
        {
            new Warehouse(1, "общий", 10000, "ул. Основная, 10"),
            new Warehouse(2, "холодный", 8000, "пр. Морозный, 5"),
            new Warehouse(3, "сортировочный", 6000, "ул. Логистическая, 15"),
            new Warehouse(4, "утилизация", 2000, "ул. Отходов, 99")
        };

        // === 24 ТОВАРА (объём 10–60 м³) ===
        var products = new List<Product>
        {
            // Долгосрочные (>=30) → общий
            new Product(1, 101, "Рис", 50, 30000, 365),
            new Product(2, 102, "Макароны", 48, 24000, 730),
            new Product(3, 101, "Сахар", 55, 22000, 1000),
            new Product(4, 103, "Консервы", 45, 31500, 720),

            // Скоропортящиеся (<30) → холодный
            new Product(5, 201, "Молоко", 40, 15000, 10),
            new Product(6, 202, "Йогурт", 35, 14000, 15),
            new Product(7, 203, "Мороженое", 50, 100000, 25),
            new Product(8, 201, "Сыр фета", 45, 90000, 20),

            // Смешанные → сортировочный
            new Product(9, 301, "Сок", 35, 17500, 180),
            new Product(10, 302, "Печенье", 32, 32000, 200),
            new Product(11, 303, "Вода", 38, 7600, 730),
            new Product(12, 301, "Сыр твёрдый", 40, 80000, 90),

            // Дополнительные
            new Product(13, 104, "Чай", 10, 20000, 1095),
            new Product(14, 102, "Соль", 50, 10000, 1825),
            new Product(15, 204, "Творог", 46, 23000, 7),
            new Product(16, 201, "Сливки", 42, 42000, 12),
            new Product(17, 203, "Ряженка", 30, 11700, 8),
            new Product(18, 202, "Сметана", 17, 3400, 10),
            new Product(19, 204, "Масло сливочное", 16, 4800, 15),
            new Product(20, 201, "Творожная масса", 21, 4200, 9),
            new Product(21, 203, "Квас", 24, 2400, 12),
            new Product(22, 202, "Айран", 19, 3040, 6),
            new Product(23, 204, "Сыр моцарелла", 26, 13000, 14),
            new Product(24, 201, "Йогурт питьевой", 14, 2800, 11)
        };

        Console.WriteLine("=== СИСТЕМА СКЛАДСКОГО УЧЁТА ===\n");

        // --- 1. Поставка товаров с оптимизацией ---
        Console.WriteLine("🔹 1. ПОСТАВКА ТОВАРОВ\n");
        DeliverShipment(warehouses, products.Where(p => p.DaysUntilExpiry >= 30).Take(4).ToList());
        DeliverShipment(warehouses, products.Where(p => p.DaysUntilExpiry < 30).Take(4).ToList());
        DeliverShipment(warehouses, new List<Product> { products[0], products[4], products[8], products[12] });

        // --- 2. Оптимизационное перемещение с сортировочного ---
        Console.WriteLine("\n🔹 2. ОПТИМИЗАЦИОННОЕ ПЕРЕМЕЩЕНИЕ С СОРТИРОВОЧНОГО СКЛАДА\n");
        OptimizeSortingWarehouse(warehouses);

        // --- 3. Ручное перемещение ---
        Console.WriteLine("\n🔹 3. РУЧНОЕ ПЕРЕМЕЩЕНИЕ ТОВАРА\n");
        ManualMoveProduct(warehouses, productId: 5, fromId: 1, toId: 2);

        // --- 4. Утилизация просроченных ---
        Console.WriteLine("\n🔹 4. ПЕРЕМЕЩЕНИЕ ПРОСРОЧКИ НА УТИЛИЗАЦИЮ\n");
        var yogurt = warehouses.SelectMany(w => w.Products).FirstOrDefault(p => p.Id == 6);
        if (yogurt != null) yogurt.DaysUntilExpiry = -3;
        MoveExpiredToUtilization(warehouses);

        // --- 5. Анализ сети ---
        Console.WriteLine("\n🔹 5. АНАЛИЗ СКЛАДСКОЙ СЕТИ\n");
        AnalyzeNetwork(warehouses);

        // --- 6. Стоимость на общем складе ---
        Console.WriteLine("\n🔹 6. СТОИМОСТЬ ТОВАРОВ НА ОБЩЕМ СКЛАДЕ\n");
        var general = warehouses.First(w => w.Type == "общий");
        Console.WriteLine($"💰 Итого: {general.CalculateTotalValue():C}");

        Console.WriteLine("\n✅ Работа завершена.");
    }

    // --- МЕТОДЫ ---

    static void DeliverShipment(List<Warehouse> whs, List<Product> shipment)
    {
        bool hasShort = shipment.Any(p => p.DaysUntilExpiry < 30);
        bool hasLong = shipment.Any(p => p.DaysUntilExpiry >= 30);
        string type = hasShort && hasLong ? "сортировочный" : hasShort ? "холодный" : "общий";

        var dest = whs
            .Where(w => w.Type == type && w.FreeVolume >= shipment.Sum(p => p.VolumePerUnit))
            .OrderBy(w => w.FreeVolume)
            .FirstOrDefault();

        if (dest == null)
        {
            Console.WriteLine($"❌ Нет подходящего склада типа «{type}».");
            return;
        }

        foreach (var p in shipment)
        {
            if (dest.TryAdd(p))
            {
                Console.WriteLine($"✅ «{p.Name}», объем={p.VolumePerUnit} м³, от=поставка, куа=Склад ID {dest.Id} (тип: {dest.Type})");
            }
        }
    }

    static void OptimizeSortingWarehouse(List<Warehouse> whs)
    {
        var sort = whs.FirstOrDefault(w => w.Type == "сортировочный");
        if (sort == null || !sort.Products.Any()) return;

        var toMove = sort.Products.ToList();
        foreach (var p in toMove)
        {
            var removed = sort.Remove(p.Id);
            if (removed == null) continue;

            string destType = removed.DaysUntilExpiry < 30 ? "холодный" : "общий";
            var dest = whs
                .Where(w => w.Type == destType && w.FreeVolume >= removed.VolumePerUnit)
                .OrderBy(w => w.FreeVolume)
                .FirstOrDefault();

            if (dest != null && dest.TryAdd(removed))
            {
                Console.WriteLine($"🔄 «{removed.Name}», объем={removed.VolumePerUnit} м³, от=Склад {sort.Id}, куа=Склад {dest.Id} (тип: {dest.Type})");
            }
            else
            {
                sort.TryAdd(removed); // возврат при нехватке места
            }
        }
    }

    static void ManualMoveProduct(List<Warehouse> whs, int productId, int fromId, int toId)
    {
        var from = whs.FirstOrDefault(w => w.Id == fromId);
        var to = whs.FirstOrDefault(w => w.Id == toId);
        var p = from?.Remove(productId);

        if (p == null || to == null)
        {
            Console.WriteLine("❌ Ошибка: товар или склад не найден.");
            return;
        }

        if (to.TryAdd(p))
        {
            Console.WriteLine($"🔄 «{p.Name}», объем={p.VolumePerUnit} м³, от=Склад {fromId}, куа=Склад {toId}");
        }
        else
        {
            from.TryAdd(p);
            Console.WriteLine($"❌ Недостаточно места на складе {toId}.");
        }
    }

    static void MoveExpiredToUtilization(List<Warehouse> whs)
    {
        var util = whs.FirstOrDefault(w => w.Type == "утилизация");
        if (util == null) return;

        foreach (var wh in whs.Where(w => w.Type != "утилизация"))
        {
            var expired = wh.Products.Where(p => p.DaysUntilExpiry <= 0).ToList();
            foreach (var p in expired)
            {
                var removed = wh.Remove(p.Id);
                if (removed != null && util.TryAdd(removed))
                {
                    Console.WriteLine($"🗑️ «{removed.Name}», объем={removed.VolumePerUnit} м³, от=Склад {wh.Id}, куа=Склад утилизации {util.Id}");
                }
            }
        }
    }

    static void AnalyzeNetwork(List<Warehouse> whs)
    {
        foreach (var wh in whs)
        {
            var issues = new List<string>();

            if (wh.Type == "сортировочный" && wh.Products.Any())
                issues.Add("требуется оптимизационное перемещение");

            if (wh.Products.Any(p => p.DaysUntilExpiry <= 0) && wh.Type != "утилизация")
                issues.Add("требуется утилизация");

            Console.WriteLine($"Склад ID {wh.Id} (тип: {wh.Type}): {(issues.Count == 0 ? "нарушений нет" : string.Join("; ", issues))}");
        }
    }
}