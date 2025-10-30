using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public static class WarehouseStorage
{
    public static void SaveCsv(string file, List<Warehouse> data)
    {
        using StreamWriter sw = new StreamWriter(file);
        foreach (var w in data)
            sw.WriteLine(w.ToCsv());
    }

    public static List<Warehouse> LoadCsv(string file)
    {
        List<Warehouse> result = new();
        if (!File.Exists(file)) return result;

        foreach (var line in File.ReadAllLines(file))
        {
            try { result.Add(Warehouse.FromCsv(line)); }
            catch { }
        }
        return result;
    }

    public static void SaveJson(string file, List<Warehouse> data)
    {
        File.WriteAllText(file, JsonSerializer.Serialize(data));
    }

    public static List<Warehouse> LoadJson(string file)
    {
        if (!File.Exists(file)) return new();
        return JsonSerializer.Deserialize<List<Warehouse>>(File.ReadAllText(file));
    }
}
