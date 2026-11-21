using Newtonsoft.Json;

namespace TempProject;

internal class Program
{
    public class Position
    {
        public int x { get; set; }
        public int y { get; set; }
    }

    public class SaveEntry
    {
        public string name { get; set; }
        public string file { get; set; }
        public DateTime updatedAt { get; set; }
    }

    public class SaveData
    {
        public string Character { get; set; }
        public string Map { get; set; }
        public Position Position { get; set; }
        public int Health { get; set; }
        public List<string> Inventory { get; set; }
    }

    public static List<SaveEntry> LoadIndex (string indexPath)
    {
        
        if (File.Exists(indexPath) == false)
        {
            Console.WriteLine($"Файл индекса не найден:{indexPath}");
            return null;
        }
        try
        {
            string txfile = File.ReadAllText(indexPath);
            List<SaveEntry> entries = JsonConvert.DeserializeObject<List<SaveEntry>>(txfile);
            if (entries == null)
            {
                Console.WriteLine("Файл индекса пуст.");
                return null;
            }
            return entries;
        }
        catch (JsonException e)
        {
            Console.WriteLine($"Некорректный JSON: {e.Message}");
            return null;
        }
        catch (IOException e)
        {
            Console.WriteLine($"Ошибка чтения индекса: {e.Message}");
            return null;
        }
    }

    public static SaveData LoadSave(string savesDirectory, SaveEntry entry)
    {
        string fpath = Path.Combine(savesDirectory, entry.name);
        if (File.Exists(fpath) == false)
        {
            Console.WriteLine($"Файл сохранения не найден: {entry.name} ({entry.file})");
            return null;
        }
        try
        {
            string json = File.ReadAllText(fpath);
            SaveData save = JsonConvert.DeserializeObject<SaveData>(json);
            if (save == null)
            {
                Console.WriteLine($"Файл сохранения пуст: {entry.file}");
                return null;
            }
            return save;
        }
        catch (JsonException e)
        {
            Console.WriteLine($"Некорректный JSON: {e.Message}");
            return null;
        }
        catch (IOException e)
        {
            Console.WriteLine($"Ошибка чтения сохранения: {e.Message}");
            return null;
        }
    }

    public static void PrintSave(SaveEntry entry, SaveData save)
    {
        Console.WriteLine($"Название:{entry.name}");
        Console.WriteLine($"Имя файла:{entry.file}");
        Console.WriteLine($"Имя персонажа:{save.Character}");
        Console.WriteLine($"Карта:{save.Map}");
        Console.WriteLine($"Координаты x:{save.Position.x} y:{save.Position.y}");
        Console.WriteLine($"HP:{save.Health}");
        Console.WriteLine($"Инвентарь:");
        if (save.Inventory.Count > 0)
        {
            foreach (var item in save.Inventory)
            {
                Console.WriteLine(item);
            }
        }
        else { Console.WriteLine("Пусто"); }
    }

    public static SaveEntry FindByName(List<SaveEntry> entries, string name)
    {
        if (entries == null || string.IsNullOrWhiteSpace(name)) return null;
        foreach (var entry in entries)
        {
            if (string.Equals(entry.name, name, StringComparison.OrdinalIgnoreCase))
            {
                return entry;
            }
        }
        Console.WriteLine("Сохранение не найдено");
        return null;
    }

    public static bool SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
    { 
        try
        {   
            string path = Path.Combine(savesDirectory, entry.file);
            string json = JsonConvert.SerializeObject(save, Formatting.Indented);
            
            File.WriteAllText(path, json);
        }
        catch (IOException e)
        {
            Console.WriteLine($"Ошибка записи файла:{e.Message}");
            return false;
        }
        catch (UnauthorizedAccessException e)
        {
            Console.WriteLine($"Ошибка записи файла:{e.Message}");
            return false;
        }
        return true;
    }

    public static bool SaveIndex(string path, List<SaveEntry> entries)
    {
        try 
        {
            string json = JsonConvert.SerializeObject(entries, Formatting.Indented);
            File.WriteAllText(path, json);
        }
        catch (IOException e)
        {
            Console.WriteLine($"Ошибка записи файла:{e.Message}");
            return false;
        }
        catch (UnauthorizedAccessException e)
        {
            Console.WriteLine($"Ошибка записи файла:{e.Message}");
            return false;
        }
        return true;
    }



    public static void Main()
    {

    }
}