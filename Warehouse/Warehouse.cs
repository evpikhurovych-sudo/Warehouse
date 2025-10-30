using System;

public class Warehouse
{
    private static int objectCount = 0;

    public string Name { get; set; }
    public string Location { get; set; }
    public int Capacity { get; set; }
    public int CurrentLoad { get; set; }
    public WarehouseType Type { get; set; }

    // Конструктори
    public Warehouse()
    {
        objectCount++;
    }

    public Warehouse(string name, string location, int capacity, int currentLoad, WarehouseType type)
    {
        Name = name;
        Location = location;
        Capacity = capacity;
        CurrentLoad = currentLoad;
        Type = type;
        objectCount++;
    }

    // Метод додавання вантажу
    public void AddCargo(int amount)
    {
        if (CurrentLoad + amount > Capacity)
            throw new InvalidOperationException("Перевищено місткість складу!");
        CurrentLoad += amount;
    }

    // Метод видалення вантажу
    public void RemoveCargo(int amount)
    {
        if (CurrentLoad - amount < 0)
            throw new InvalidOperationException("Неможливо видалити більше, ніж є!");
        CurrentLoad -= amount;
    }

    // Метод підрахунку створених об’єктів
    public static int GetObjectCount() => objectCount;

    // Метод перетворення рядка у Warehouse
    public static Warehouse Parse(string s)
    {
        var parts = s.Split(';');
        if (parts.Length != 5)
            throw new FormatException("Неправильний формат рядка для Warehouse.");

        return new Warehouse(
            parts[0],
            parts[1],
            int.Parse(parts[2]),
            int.Parse(parts[3]),
            Enum.Parse<WarehouseType>(parts[4])
        );
    }

    // Метод спроби парсингу
    public static bool TryParse(string s, out Warehouse result)
    {
        result = null;
        try
        {
            result = Parse(s);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public override string ToString()
        => $"Склад: {Name}, Місто: {Location}, Місткість: {Capacity}, Завантажено: {CurrentLoad}, Тип: {Type}";

    public string ToCsv()
        => $"{Name};{Location};{Capacity};{CurrentLoad};{Type}";

    public static Warehouse FromCsv(string csv)
    {
        var p = csv.Split(';');
        return new Warehouse(
            p[0],
            p[1],
            int.Parse(p[2]),
            int.Parse(p[3]),
            Enum.Parse<WarehouseType>(p[4])
        );
    }
}
