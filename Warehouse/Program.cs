using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        List<Warehouse> warehouses = new List<Warehouse>();

        int choice;
        do
        {
            Console.WriteLine("\n===== МЕНЮ =====");
            Console.WriteLine("1 – Додати об’єкт");
            Console.WriteLine("2 – Переглянути всі об’єкти");
            Console.WriteLine("3 – Знайти об’єкт");
            Console.WriteLine("4 – Продемонструвати поведінку (AddCargo / RemoveCargo)");
            Console.WriteLine("5 – Видалити об’єкт");
            Console.WriteLine("6 – Продемонструвати static-методи");
            Console.WriteLine("7 – Зберегти у .csv");
            Console.WriteLine("8 – Зчитати з .csv");
            Console.WriteLine("9 – Зберегти у .json");
            Console.WriteLine("10 – Зчитати з .json");
            Console.WriteLine("11 – Очистити колекцію об’єктів");
            Console.WriteLine("0 – Вийти з програми");
            Console.Write("Ваш вибір: ");

            int.TryParse(Console.ReadLine(), out choice);
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    AddWarehouse(warehouses);
                    break;

                case 2:
                    if (warehouses.Count == 0)
                        Console.WriteLine("❌ Колекція порожня.");
                    else
                        warehouses.ForEach(w => Console.WriteLine(w));
                    break;

                case 3:
                    Console.Write("Введіть назву складу: ");
                    string name = Console.ReadLine();
                    var found = warehouses.Find(x => x.Name == name);
                    Console.WriteLine(found != null ? found.ToString() : "❌ Не знайдено.");
                    break;

                case 4:
                    DemonstrateBehavior();
                    break;

                case 5:
                    Console.Write("Введіть назву для видалення: ");
                    warehouses.RemoveAll(w => w.Name == Console.ReadLine());
                    Console.WriteLine("✅ Об’єкт видалено.");
                    break;

                case 6:
                    DemonstrateStaticMethods();
                    break;

                case 7:
                    WarehouseStorage.SaveCsv("warehouses.csv", warehouses);
                    Console.WriteLine("✅ Збережено у CSV.");
                    break;

                case 8:
                    warehouses.AddRange(WarehouseStorage.LoadCsv("warehouses.csv"));
                    Console.WriteLine("✅ Дані додані з CSV.");
                    break;

                case 9:
                    WarehouseStorage.SaveJson("warehouses.json", warehouses);
                    Console.WriteLine("✅ Збережено у JSON.");
                    break;

                case 10:
                    warehouses.AddRange(WarehouseStorage.LoadJson("warehouses.json"));
                    Console.WriteLine("✅ Дані додані з JSON.");
                    break;

                case 11:
                    warehouses.Clear();
                    Console.WriteLine("✅ Колекцію очищено.");
                    break;

                case 0:
                    Console.WriteLine("👋 Вихід із програми...");
                    break;

                default:
                    Console.WriteLine("❌ Невірний вибір.");
                    break;
            }

        } while (choice != 0);
    }

    static void AddWarehouse(List<Warehouse> warehouses)
    {
        Console.Write("Назва: ");
        string name = Console.ReadLine();

        Console.Write("Місто: ");
        string location = Console.ReadLine();

        Console.Write("Місткість: ");
        int capacity = int.Parse(Console.ReadLine());

        Console.Write("Завантажено: ");
        int currentLoad = int.Parse(Console.ReadLine());

        Console.Write("Тип (0-Central, 1-Regional, 2-Temporary): ");
        WarehouseType type = (WarehouseType)int.Parse(Console.ReadLine());

        warehouses.Add(new Warehouse(name, location, capacity, currentLoad, type));
        Console.WriteLine("✅ Додано!");
    }

    static void DemonstrateBehavior()
    {
        var w = new Warehouse("Test", "Kyiv", 500, 200, WarehouseType.Central);
        Console.WriteLine($"Початкове завантаження: {w.CurrentLoad}");
        w.AddCargo(100);
        Console.WriteLine($"Після додавання 100: {w.CurrentLoad}");
        w.RemoveCargo(50);
        Console.WriteLine($"Після видалення 50: {w.CurrentLoad}");
    }

    static void DemonstrateStaticMethods()
    {
        Console.WriteLine($"Кількість створених об’єктів: {Warehouse.GetObjectCount()}");
    }
}
