using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace GameServer
{
    public static class DataGenerator
    {
        private static readonly Random Random = new();

        public static void GenerateFile(string filePath)
        {
            using var writer = new StreamWriter(filePath, false, Encoding.UTF8);

            for (var i = 1; i <= 10000; i++)
            {
                var login = $"Player{i:D5}";
                var level = Random.Next(1, 101);
                var health = Random.Next(50, 150);
                var isOnline = Random.Next(0, 2) == 1 ? "true" : "false";

                writer.WriteLine($"{login}|{level}|{health}|{isOnline}");
            }
            Console.WriteLine("Файл players.csv успешно создан (10000 записей).");
        }
    }

    public class Player
    {
        public string Login { get; }
        public int Level { get; private set; }
        public int Health { get; private set; }
        public bool IsOnline { get; private set; }

        public Player(string login, int level, int health, bool isOnline)
        {
            Login = login;
            Level = level;
            Health = health;
            IsOnline = isOnline;
        }

        public void Connect() => IsOnline = true;
        public void Disconnect() => IsOnline = false;

        public void UpdateStats(int newLevel, int newHealth)
        {
            Level = newLevel;
            Health = newHealth;
        }

        public override string ToString()
        {
            return $"[{Login}] Уровень: {Level}, Здоровье: {Health}, В сети: {(IsOnline ? "Да" : "Нет")}";
        }
    }

    public class GameServer
    {
        private readonly List<Player> _playersList = new();
        private readonly Dictionary<string, Player> _playersDict = new();

        public void LoadFromCsv(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Файл не найден.");
                return;
            }

            var lines = File.ReadAllLines(filePath, Encoding.UTF8);
            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length == 4)
                {
                    var login = parts[0];
                    var level = int.Parse(parts[1]);
                    var health = int.Parse(parts[2]);
                    var isOnline = parts[3].Trim().ToLower() == "true";

                    var player = new Player(login, level, health, isOnline);
                    _playersList.Add(player);
                    _playersDict[login] = player;
                }
            }
            Console.WriteLine($"Загружено {_playersList.Count} игроков из файла.");
        }

        public void ConnectPlayer(string login, int level, int health)
        {
            if (_playersDict.ContainsKey(login))
            {
                Console.WriteLine("Игрок с таким логином уже существует!");
                return;
            }

            var newPlayer = new Player(login, level, health, true);
            _playersList.Add(newPlayer);
            _playersDict[login] = newPlayer;
            Console.WriteLine($"Игрок {login} успешно подключен.");
        }

        public void DisconnectPlayer(string login)
        {
            if (_playersDict.TryGetValue(login, out var player))
            {
                player.Disconnect();
                Console.WriteLine($"Игрок {login} отключен.");
            }
            else
            {
                Console.WriteLine("Игрок не найден.");
            }
        }

        public Player FindPlayer(string login)
        {
            _playersDict.TryGetValue(login, out var player);
            return player;
        }

        public void ShowPlayerInfo(string login)
        {
            var player = FindPlayer(login);
            if (player != null)
            {
                Console.WriteLine("\n--- Информация об игроке ---");
                Console.WriteLine(player);
                Console.WriteLine("------------------------------------------\n");
            }
            else
            {
                Console.WriteLine("\nИгрок не найден.\n");
            }
        }

        public void ShowAllPlayers()
        {
            Console.WriteLine($"\n--- Список всех игроков ({_playersList.Count}) ---");
            foreach (var player in _playersList)
            {
                Console.WriteLine(player);
            }
            Console.WriteLine("------------------------------------------\n");
        }

        public void ChangePlayerStats(string login, int newLevel, int newHealth)
        {
            if (_playersDict.TryGetValue(login, out var player))
            {
                player.UpdateStats(newLevel, newHealth);
                Console.WriteLine($"Характеристики игрока {login} обновлены.");
            }
            else
            {
                Console.WriteLine("Игрок не найден.");
            }
        }

        public void RunPerformanceTest()
        {
            if (_playersList.Count == 0)
            {
                Console.WriteLine("Недостаточно данных для теста.");
                return;
            }

            string targetLogin = _playersList[_playersList.Count - 1].Login;
            int iterations = 10000;

            Console.WriteLine($"\n--- Тест производительности ---");
            Console.WriteLine($"Целевой игрок: {targetLogin}");
            Console.WriteLine($"Количество итераций: {iterations}\n");

            var stopwatchList = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                var found = _playersList.FirstOrDefault(p => p.Login == targetLogin);
            }
            stopwatchList.Stop();

            var stopwatchDict = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                _playersDict.TryGetValue(targetLogin, out var found);
            }
            stopwatchDict.Stop();

            Console.WriteLine($"Время поиска в List:        {stopwatchList.Elapsed.TotalMilliseconds:F2} мс");
            Console.WriteLine($"Время поиска в Dictionary:  {stopwatchDict.Elapsed.TotalMilliseconds:F2} мс");
            Console.WriteLine($"Словарь быстрее примерно в:  {(stopwatchList.Elapsed.TotalMilliseconds / Math.Max(1, stopwatchDict.Elapsed.TotalMilliseconds)):F1} раз\n");
        }

        public void ShowMenu()
        {
            Console.WriteLine("\n1 - Подключить игрока");
            Console.WriteLine("2 - Отключить игрока");
            Console.WriteLine("3 - Показать всех игроков");
            Console.WriteLine("4 - Найти игрока по логину");
            Console.WriteLine("5 - Изменить характеристики игрока");
            Console.WriteLine("6 - Показать информацию о выбранном игроке");
            Console.WriteLine("7 - Запустить тест производительности");
            Console.WriteLine("0 - Выход");
            Console.Write("Выберите действие: ");
        }
    }

    internal class Program
    {
        public static void Main()
        {
            string filePath = "players.csv";

            if (!File.Exists(filePath))
            {
                Console.WriteLine("База данных не найдена. Запускаем генерацию файла players.csv...");
                DataGenerator.GenerateFile(filePath);
                Console.WriteLine("Генерация завершена.\n");
            }

            var server = new GameServer();
            server.LoadFromCsv(filePath);

            while (true)
            {
                Console.Clear();
                server.ShowMenu();
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введите логин: ");
                        var login = Console.ReadLine();
                        Console.Write("Введите уровень: ");
                        int.TryParse(Console.ReadLine(), out int level);
                        Console.Write("Введите здоровье: ");
                        int.TryParse(Console.ReadLine(), out int health);
                        server.ConnectPlayer(login, level, health);
                        Console.Write("Нажмите на лубую кнопку чтобы продолжить: ");
                        Console.ReadKey(true);
                        break;

                    case "2":
                        Console.Write("Введите логин для отключения: ");
                        server.DisconnectPlayer(Console.ReadLine());
                        Console.Write("Нажмите на лубую кнопку чтобы продолжить: ");
                        Console.ReadKey(true);
                        break;

                    case "3":
                        server.ShowAllPlayers();
                        Console.Write("Нажмите на лубую кнопку чтобы продолжить: ");
                        Console.ReadKey(true);
                        break;

                    case "4":
                        Console.Write("Введите логин для поиска: ");
                        var searchLogin = Console.ReadLine();
                        if (server.FindPlayer(searchLogin) != null)
                        {
                            Console.WriteLine($" Игрок '{searchLogin}' найден в системе.");
                        }
                        else
                        {
                            Console.WriteLine($" Игрок '{searchLogin}' не найден.");
                        }
                        Console.Write("Нажмите на лубую кнопку чтобы продолжить: ");
                        Console.ReadKey(true);
                        break;

                    case "5":
                        Console.Write("Введите логин: ");
                        var updLogin = Console.ReadLine();
                        Console.Write("Новый уровень: ");
                        int.TryParse(Console.ReadLine(), out int newLevel);
                        Console.Write("Новое здоровье: ");
                        int.TryParse(Console.ReadLine(), out int newHealth);
                        server.ChangePlayerStats(updLogin, newLevel, newHealth);
                        Console.Write("Нажмите на лубую кнопку чтобы продолжить: ");
                        Console.ReadKey(true);
                        break;

                    case "6":
                        Console.Write("Введите логин игрока для отображения информации: ");
                        server.ShowPlayerInfo(Console.ReadLine());
                        Console.Write("Нажмите на лубую кнопку чтобы продолжить: ");
                        Console.ReadKey(true);
                        break;

                    case "7":
                        server.RunPerformanceTest();
                        Console.Write("Нажмите на лубую кнопку чтобы продолжить: ");
                        Console.ReadKey(true);
                        break;

                    case "0":
                        Console.WriteLine("Выход из программы.");
                        Console.ReadKey(true);
                        return;

                    default:
                        Console.WriteLine("Неверный ввод, попробуйте снова.");
                        Console.Write("Нажмите на лубую кнопку чтобы продолжить: ");
                        Console.ReadKey(true);
                        break;
                }
            }
        }
    }
}
