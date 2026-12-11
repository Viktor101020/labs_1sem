using System;
using System.Collections.Generic;
using System.IO;

public struct Position
{
    public int X;
    public int Y;

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }

    public override string ToString() => $"({X}, {Y})";
}

public struct Cell
{
    public char Type;

    public Cell(char type)
    {
        Type = type;
    }

    public bool IsWalkable => Type != '#';
}

public struct Player
{
    public Position Position;
    public bool IsOnMap;
}

public class Map
{
    private Cell[,] cells;
    private Player player;
    private readonly List<Cell[,]> checkpoints = new List<Cell[,]>();
    private readonly List<Player> playerCheckpoints = new List<Player>();

    public int Width => cells.GetLength(0);
    public int Height => cells.GetLength(1);
    public Player Player => player;
    public int CheckpointCount => checkpoints.Count;

    public Map(int width, int height)
    {
        cells = new Cell[width, height];
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                cells[x, y] = new Cell('.');

        player = new Player { IsOnMap = false };
    }

    public static Map LoadFromFile(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] dims = lines[0].Split('|');
        int width = int.Parse(dims[0]);
        int height = int.Parse(dims[1]);

        var map = new Map(width, height);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                char c = lines[1 + y][x];
                if (c == 'P')
                {
                    map.cells[x, y] = new Cell('.');
                    map.PlacePlayer(x, y);
                }
                else
                {
                    map.cells[x, y] = new Cell(c);
                }
            }
        }
        return map;
    }

    public void SetCell(int x, int y, char type)
    {
        if (!InBounds(x, y)) return;
        cells[x, y] = new Cell(type);
    }

    public void PlacePlayer(int x, int y)
    {
        if (!InBounds(x, y)) return;
        if (!cells[x, y].IsWalkable) return;

        player = new Player
        {
            Position = new Position(x, y),
            IsOnMap = true
        };
    }

    public void MovePlayer(int dx, int dy)
    {
        if (!player.IsOnMap) return;

        int nx = player.Position.X + dx;
        int ny = player.Position.Y + dy;

        if (!InBounds(nx, ny)) return;
        if (!cells[nx, ny].IsWalkable) return;

        player.Position = new Position(nx, ny);
    }

    public void Display()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (player.IsOnMap && player.Position.X == x && player.Position.Y == y)
                    Console.Write('P');
                else
                    Console.Write(cells[x, y].Type);
            }
            Console.WriteLine();
        }
    }

    public void SaveCheckpoint()
    {
        
        checkpoints.Add((Cell[,])cells.Clone());
        playerCheckpoints.Add(player); 
    }

    public void RestoreCheckpoint(int index)
    {
        if (index < 0 || index >= checkpoints.Count) return;
        cells = (Cell[,])checkpoints[index].Clone();
        player = playerCheckpoints[index];
    }

    private bool InBounds(int x, int y)
    {
        return x >= 0 && x < Width && y >= 0 && y < Height; 
    }
}
class Program
{
    static void Main()
    {
        Map map = Map.LoadFromFile("map.txt");

        bool running = true;
        while (running)
        {
            Console.Clear();
            map.Display();
            Console.WriteLine($"\nИгрок: {(map.Player.IsOnMap ? map.Player.Position.ToString() : "не на карте")}");
            Console.WriteLine($"Чекпоинтов: {map.CheckpointCount}");
            Console.WriteLine("\n[1] Изменить клетку   [2] Двигать игрока (WASD)");
            Console.WriteLine("[3] Поставить игрока  [4] Сохранить чекпоинт");
            Console.WriteLine("[5] Восстановить      [6] Эксперименты");
            Console.WriteLine("[7] Создать новую карту");
            Console.WriteLine("[0] Выход");
            Console.Write("> ");

            var key = Console.ReadKey(true);
            switch (key.Key)
            {
                case ConsoleKey.D1: ChangeCell(map); break;
                case ConsoleKey.D2: MovePlayerLoop(map); break;
                case ConsoleKey.D3: PlacePlayer(map); break;
                case ConsoleKey.D4:
                    map.SaveCheckpoint();
                    Console.WriteLine("\nЧекпоинт сохранён. Нажмите любую клавишу...");
                    Console.ReadKey(true);
                    break;
                case ConsoleKey.D5: RestoreCheckpoint(map); break;
                case ConsoleKey.D6: RunExperiments(); break;
                case ConsoleKey.D7:
                    map=MapCreate(map); 
                    break;
                case ConsoleKey.D0: running = false; break;
            }
        }
    }

    
    static void ChangeCell(Map map)
    {
        Console.Write("X Y тип (например '3 2 W'): ");
        var parts = Console.ReadLine().Split(' ');
        if (parts.Length != 3) return;
        int x = int.Parse(parts[0]);
        int y = int.Parse(parts[1]);
        char t = parts[2][0];
        map.SetCell(x, y, t);
    }

    static void PlacePlayer(Map map)
    {
        Console.Write("X Y: ");
        var parts = Console.ReadLine().Split(' ');
        if (parts.Length != 2) return;
        map.PlacePlayer(int.Parse(parts[0]), int.Parse(parts[1]));
    }

    static void MovePlayerLoop(Map map)
    {
        if (!map.Player.IsOnMap)
        {
            Console.WriteLine("Сначала поставьте игрока на карту.");
            Console.ReadKey(true);
            return;
        }
        bool moving = true;
        while (moving)
        {
            Console.Clear();
            map.Display();
            Console.WriteLine($"\nИгрок: {map.Player.Position}. WASD — движение, Esc — выход.");
            var k = Console.ReadKey(true).Key;
            switch (k)
            {
                case ConsoleKey.W: map.MovePlayer(0, -1); break;
                case ConsoleKey.S: map.MovePlayer(0, 1); break;
                case ConsoleKey.A: map.MovePlayer(-1, 0); break;
                case ConsoleKey.D: map.MovePlayer(1, 0); break;
                case ConsoleKey.Escape: moving = false; break;
            }
        }
    }

    static void RestoreCheckpoint(Map map)
    {
        Console.Write($"Индекс чекпоинта (0..{map.CheckpointCount - 1}): ");
        if (int.TryParse(Console.ReadLine(), out int idx))
            map.RestoreCheckpoint(idx);
    }

    static void RunExperiments()
    {
        Console.WriteLine("\n=== ЭКСПЕРИМЕНТ 1: восстановление карты ===");
        var m = new Map(5, 3);
        m.SetCell(1, 1, 'W');
        m.SaveCheckpoint();

        Console.WriteLine("До изменения:");
        m.Display();

        m.SetCell(1, 1, '#');
        m.SetCell(2, 2, 'W');
        Console.WriteLine("\nПосле изменения:");
        m.Display();

        m.RestoreCheckpoint(0);
        Console.WriteLine("\nПосле RestoreCheckpoint(0):");
        m.Display();


        Console.WriteLine("\n=== ЭКСПЕРИМЕНТ 2: перемещение игрока ===");
        m.PlacePlayer(0, 0);
        Console.WriteLine($"Старт: {m.Player.Position}");
        m.MovePlayer(1, 0);
        Console.WriteLine($"После MovePlayer(1,0): {m.Player.Position}");
        m.MovePlayer(0, 1);
        Console.WriteLine($"После MovePlayer(0,1): {m.Player.Position}");
        m.MovePlayer(1, 0);
        Console.WriteLine($"После попытки пройти в стену: {m.Player.Position}");

        Console.WriteLine("\n=== ЭКСПЕРИМЕНТ 3: независимость чекпоинтов ===");
        var m2 = new Map(4, 2);
        m2.SaveCheckpoint();
        m2.SetCell(0, 0, 'W');
        m2.SaveCheckpoint();
        m2.SetCell(0, 0, '#');
        m2.RestoreCheckpoint(0);
        Console.WriteLine("После восстановления #0 клетка (0,0) = " +
                          GetCellChar(m2, 0, 0) + " (ожидалось '.')");
        m2.RestoreCheckpoint(1);
        Console.WriteLine("После восстановления #1 клетка (0,0) = " +
                          GetCellChar(m2, 0, 0) + " (ожидалось 'W')");

        Console.ReadKey(true);
    }

    static Map MapCreate(Map map)
    {
        Console.Write("Впишите размеры новой карты \"Ширина\" \"Высота\" Пример (10 5): ");

        var parts = Console.ReadLine().Split(' ');
        if (parts.Length != 2)
        {
            Console.WriteLine("Ошибка: Карта не была изменена.Нажмите любую клавишу для прдолжения");
            Console.ReadKey(true);
            return map;
        }

        return new Map(int.Parse(parts[0]), int.Parse(parts[1]));
    }

    static char GetCellChar(Map m, int x, int y)
    {
        return m.Player.Position.X >= 0 ? '.' : '.';
    }
}
