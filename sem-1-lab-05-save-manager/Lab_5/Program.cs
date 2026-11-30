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
        string fpath = Path.Combine(savesDirectory, entry.file);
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

    public static bool CreateBackup(string savesDirect, string backDirect, SaveEntry entry)
    {
        string source = Path.Combine(savesDirect, entry.file);
        string dest = Path.Combine(backDirect, entry.file);
        if (!File.Exists(source))
        {
            Console.WriteLine("Нечего копировать: файл сохранения отсутствует");
            return false;
        }
        
        try
        {
            File.Copy(source, dest, overwrite: true);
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
        Console.WriteLine($"Резервная копия создана: <{entry.file}>");
        return true;
    }

    public static bool RestoreBackup(string savesDirect, string backDirect, SaveEntry entry)
    {
        string source = Path.Combine(savesDirect, entry.file);
        string dest = Path.Combine(backDirect, entry.file);
        if (!File.Exists(dest))
        {
            Console.WriteLine("Нечего копировать: файл копии отсутствует");
            return false;
        }
        try
        {
            File.Copy(source, dest, overwrite: true);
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
        Console.WriteLine("Файл восстоновлен");
        return true;
    }

    public static bool DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        string path = Path.Combine(savesDirectory, entry.file);
        bool filedel = false;
       
        if (!File.Exists(path))
        {
            Console.WriteLine("Файл сохранения отсутствует");
        }
        else
        {
            try
            {
                File.Delete(path);
                filedel = true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Ошибка: {e}");
                filedel = false;
            }
        }
        entries.Remove(entry);
        bool save = SaveIndex(indexPath, entries);
        return filedel && save;
    }

    public static void EnsureDirectories(string file)
    {
        string? directory = Path.GetDirectoryName(file);
        Console.WriteLine(directory);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    public static void Main()
    {
        string indexPath = "index.json";
        string savDirect = "saves";
        string backDirect = "backups";

        Directory.CreateDirectory(savDirect);
        Directory.CreateDirectory(backDirect);

        List<SaveEntry> entries = LoadIndex(indexPath);

        if (entries == null)
        {
            Console.WriteLine("Работа программы завершена.");
        }
        else
        {
            bool running = true;
            while (running)
            {

                Console.WriteLine("=== Менеджер сохранений ===");
                Console.WriteLine("1. Показать список сохранений");
                Console.WriteLine("2. Посмотреть данные сохранения");
                Console.WriteLine("3. Изменить данные персонажа");
                Console.WriteLine("4. Создать резервную копию");
                Console.WriteLine("5. Восстановить резервную копию");
                Console.WriteLine("6. Удалить сохранение");
                Console.WriteLine("7. Выйти");
                Console.Write("Выбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        if (entries.Count == 0)
                        {
                            Console.WriteLine("Сохранений нет.");
                            break;
                        }
                        Console.WriteLine("Name:                File:                Date:");
                        foreach (SaveEntry entry1 in entries)
                        {
                            Console.WriteLine($"{entry1.name,-20} {entry1.file,-20} {entry1.updatedAt:yyyy-MM-ddTHH:mm:ss}");
                        }
                        break;
                    case "2":
                        Console.Write("Введите имя сохранения: ");
                        string name = Console.ReadLine();
                        SaveEntry entry = FindByName(entries, name);
                        if (entry == null)
                            return;
                        SaveData save = LoadSave(savDirect, entry);
                        if (save == null)
                            return;
                        PrintSave(entry, save);
                        break;
                    case "3":
                        Console.Write("Введите имя сохранения: ");
                        string name3 = Console.ReadLine();

                        SaveEntry entry3 = FindByName(entries, name3);
                        if (entry3 == null) return;

                        SaveData save3 = LoadSave(savDirect, entry3);
                        if (save3 == null) return;

                        Console.WriteLine("Оставьте поле пустым, чтобы не менять.");

                        Console.Write($"Карта [{save3.Map}]: ");
                        string map = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(map))
                            save3.Map = map;

                        
                        Console.Write($"X [{save3.Position?.x}]: ");
                        string xStr = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(xStr) && int.TryParse(xStr, out int x))
                            save3.Position.x = x;
                        else if (!string.IsNullOrWhiteSpace(xStr))
                            Console.WriteLine("Некорректное число — X не изменён.");

                        Console.Write($"Y [{save3.Position?.y}]: ");
                        string yStr = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(yStr) && int.TryParse(yStr, out int y))
                            save3.Position.y = y;
                        else if (!string.IsNullOrWhiteSpace(yStr))
                            Console.WriteLine("Некорректное число — Y не изменён.");

                        Console.Write($"Здоровье [{save3.Health}]: ");
                        string hpStr = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(hpStr) && int.TryParse(hpStr, out int hp))
                            save3.Health = hp;
                        else if (!string.IsNullOrWhiteSpace(hpStr))
                            Console.WriteLine("Некорректное число — здоровье не изменено.");

                        Console.Write($"Инвентарь через запятую [{string.Join(", ", save3.Inventory ?? new List<string>())}]: ");
                        string invStr = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(invStr))
                        {
                            save3.Inventory = invStr.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList();
                        }

                        if (!SaveGame(savDirect, entry3, save3))
                            return;

                        entry3.updatedAt = DateTime.Now;

                        if (!SaveIndex(indexPath, entries))
                            return;
                        Console.WriteLine("Изменения сохранены.");
                        break;
                    case "4":
                        Console.Write("Введите имя сохранения: ");
                        string name4 = Console.ReadLine();

                        SaveEntry entry4 = FindByName(entries, name4);
                        if (entry4 == null)
                            return;

                        CreateBackup(savDirect, backDirect, entry4);
                        break;
                    case "5":
                        Console.Write("Введите имя сохранения: ");
                        string name5 = Console.ReadLine();

                        SaveEntry entry5 = FindByName(entries, name5);
                        if (entry5 == null)
                            return;

                        RestoreBackup(savDirect, backDirect, entry5);
                        break;
                    case "6":
                        Console.Write("Введите имя сохранения которое нужно удалить: ");
                        string name6 = Console.ReadLine();

                        SaveEntry entry6 = FindByName(entries, name6);
                        if (entry6 == null)
                            return;

                        DeleteSave(savDirect,indexPath,entries,entry6);
                        break;
                    case "7":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Неизвестная команда. Попробуйте снова.");
                        break;
                }
            }
        }
    }
}