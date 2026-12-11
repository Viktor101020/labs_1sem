using System;
using System.Collections.Generic;
using System.Linq;

namespace RpgCharacter
{
    public class Item
    {
        public string Name { get; }
        public int Weight { get; }
        public int Value { get; }

        public Item(string name, int weight, int value)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название предмета не может быть пустым.", nameof(name));
            if (weight < 0)
                throw new ArgumentException("Вес предмета не может быть отрицательным.", nameof(weight));
            if (value < 0)
                throw new ArgumentException("Ценность предмета не может быть отрицательной.", nameof(value));

            Name = name;
            Weight = weight;
            Value = value;
        }

        public override string ToString() => $"{Name} (вес: {Weight}, цена: {Value})";
    }
}


namespace RpgCharacter
{
    public class Inventory
    {
        private readonly List<Item> _items = new List<Item>();

        public int Count => _items.Count;

        public IReadOnlyList<Item> Items => _items.AsReadOnly();

        public void AddItem(Item item)
        {
            if (item == null)
                throw new InvalidOperationException("Нельзя добавить несуществующий предмет.");

            _items.Add(item);
        }

        public void RemoveItem(Item item)
        {
            if (item == null)
                throw new InvalidOperationException("Нельзя удалить несуществующий предмет.");

            if (!_items.Remove(item))
                throw new InvalidOperationException($"Предмета \"{item.Name}\" нет в инвентаре.");
        }

        public void RemoveItemByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidOperationException("Название предмета не может быть пустым.");

            var item = _items.FirstOrDefault(i => i.Name == name);
            if (item == null)
                throw new InvalidOperationException($"Предмета \"{name}\" нет в инвентаре.");

            _items.Remove(item);
        }

        public override string ToString()
        {
            if (_items.Count == 0)
                return "Инвентарь пуст.";

            return string.Join("\n  ", _items.Select(i => "- " + i));
        }
    }
}


namespace RpgCharacter
{
    public class Character
    {
        public string Name { get; }
        public int MaxHealth { get; }

        private string _characterClass;
        private int _level;
        private int _experience;
        private int _health;
        private int _gold;
        private int _strength;
        private int _defense;

        private readonly Inventory _inventory = new Inventory();

        public string CharacterClass => _characterClass;
        public int Level => _level;
        public int Experience => _experience;
        public int Health => _health;
        public int Gold => _gold;
        public int Strength => _strength;
        public int Defense => _defense;
        public Inventory Inventory => _inventory;

        public Character(string name, string characterClass, int maxHealth,
                         int level, int experience, int gold,
                         int strength, int defense)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя персонажа не может быть пустым.", nameof(name));
            if (maxHealth <= 0)
                throw new ArgumentException("Максимальное здоровье должно быть положительным.", nameof(maxHealth));
            if (level < 1)
                throw new ArgumentException("Уровень должен быть не меньше 1.", nameof(level));
            if (experience < 0)
                throw new ArgumentException("Опыт не может быть отрицательным.", nameof(experience));
            if (gold < 0)
                throw new ArgumentException("Количество золота не может быть отрицательным.", nameof(gold));

            Name = name;
            _characterClass = characterClass ?? "";
            MaxHealth = maxHealth;
            _level = level;
            _experience = experience;
            _health = maxHealth;
            _gold = gold;
            _strength = strength;
            _defense = defense;
        }

        public static Character LoadFromFile(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Файл {path} не найден.");

            var line = File.ReadAllText(path).Trim();
            var parts = line.Split('|');

            if (parts.Length < 8)
                throw new FormatException("Неверный формат файла character.txt.");

            return new Character(
                name: parts[0],
                characterClass: parts[1],
                maxHealth: int.Parse(parts[2]),
                level: int.Parse(parts[3]),
                experience: int.Parse(parts[4]),
                gold: int.Parse(parts[5]),
                strength: int.Parse(parts[6]),
                defense: int.Parse(parts[7])
            );
        }


        public void TakeDamage(int damage)
        {
            if (damage < 0)
                throw new ArgumentException("Урон не может быть отрицательным.", nameof(damage));

            int actualDamage = Math.Max(0, damage - _defense);
            _health = Math.Max(0, _health - actualDamage);
        }

        public void Heal(int amount)
        {
            if (amount < 0)
                throw new ArgumentException("Количество лечения не может быть отрицательным.", nameof(amount));

            _health = Math.Min(MaxHealth, _health + amount);
        }

        public void GainExperience(int amount)
        {
            if (amount < 0)
                throw new ArgumentException("Количество опыта не может быть отрицательным.", nameof(amount));

            _experience += amount;
        }

        public void GainGold(int amount)
        {
            if (amount < 0)
                throw new ArgumentException("Количество золота не может быть отрицательным.", nameof(amount));

            _gold += amount;
        }

        public void SpendGold(int amount)
        {
            if (amount < 0)
                throw new ArgumentException("Нельзя потратить отрицательное количество золота.", nameof(amount));
            if (amount > _gold)
                throw new InvalidOperationException(
                    $"Недостаточно золота. Требуется {amount}, имеется {_gold}.");

            _gold -= amount;
        }

        public void LevelUp()
        {
            _level++;
            _strength += 2;
            _defense += 1;
            _health = MaxHealth;
        }

        public void DisplayInfo()
        {
            Console.WriteLine("=== Информация о персонаже ===");
            Console.WriteLine($"Имя:            {Name}");
            Console.WriteLine($"Класс:          {_characterClass}");
            Console.WriteLine($"Уровень:        {_level}");
            Console.WriteLine($"Опыт:           {_experience}");
            Console.WriteLine($"Здоровье:       {_health} / {MaxHealth}");
            Console.WriteLine($"Золото:         {_gold}");
            Console.WriteLine($"Сила:           {_strength}");
            Console.WriteLine($"Защита:         {_defense}");
            Console.WriteLine("=== Инвентарь ===");
            Console.WriteLine(Inventory);
            Console.WriteLine("================================");
        }
    }
}

namespace RpgCharacter
{
    class Program
    {
        static void Main(string[] args)
        {
            Character player;
            try
            {
                player = Character.LoadFromFile("character.txt");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки персонажа: {ex.Message}");
                return;
            }

            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine("1 - Показать информацию о персонаже");
                Console.WriteLine("2 - Получить урон");
                Console.WriteLine("3 - Восстановить здоровье");
                Console.WriteLine("4 - Получить опыт");
                Console.WriteLine("5 - Получить золото");
                Console.WriteLine("6 - Потратить золото");
                Console.WriteLine("7 - Повысить уровень");
                Console.WriteLine("8 - Добавить предмет в инвентарь");
                Console.WriteLine("9 - Удалить предмет из инвентаря");
                Console.WriteLine("0 - Выход");
                Console.Write("Выберите действие: ");

                string input = Console.ReadLine();

                try
                {
                    switch (input)
                    {
                        case "1":
                            player.DisplayInfo();
                            Console.ReadKey(true);
                            break;

                        case "2":
                            Console.Write("Введите количество полученного урона: ");
                            player.TakeDamage(ReadInt());
                            Console.WriteLine($"Урон получен. Здоровье: {player.Health}/{player.MaxHealth}");
                            Console.ReadKey(true);
                            break;

                        case "3":
                            Console.Write("Введите количество лечения: ");
                            player.Heal(ReadInt());
                            Console.WriteLine($"Здоровье восстановлено: {player.Health}/{player.MaxHealth}");
                            Console.ReadKey(true);
                            break;

                        case "4":
                            Console.Write("Введите количество полученного опыта: ");
                            player.GainExperience(ReadInt());
                            Console.WriteLine($"Опыт получен. Всего: {player.Experience}");
                            Console.ReadKey(true);
                            break;

                        case "5":
                            Console.Write("Введите количество полученного золота: ");
                            player.GainGold(ReadInt());
                            Console.WriteLine($"Золото получено. Всего: {player.Gold}");
                            Console.ReadKey(true);
                            break;

                        case "6":
                            Console.Write("Введите количество золота для траты: ");
                            player.SpendGold(ReadInt());
                            Console.WriteLine($"Золото потрачено. Осталось: {player.Gold}");
                            Console.ReadKey(true);
                            break;

                        case "7":
                            player.LevelUp();
                            Console.WriteLine($"Уровень повышен! Новый уровень: {player.Level}");
                            Console.ReadKey(true);
                            break;

                        case "8":
                            Console.Write("Название предмета: ");
                            string name = Console.ReadLine();
                            Console.Write("Вес предмета: ");
                            int weight = ReadInt();
                            Console.Write("Ценность предмета: ");
                            int value = ReadInt();
                            player.Inventory.AddItem(new Item(name, weight, value));
                            Console.WriteLine("Предмет добавлен в инвентарь.");
                            Console.ReadKey(true);
                            break;

                        case "9":
                            Console.Write("Название предмета для удаления: ");
                            string itemName = Console.ReadLine();
                            player.Inventory.RemoveItemByName(itemName);
                            Console.WriteLine("Предмет удалён из инвентаря.");
                            Console.ReadKey(true);
                            break;

                        case "0":
                            running = false;
                            Console.WriteLine("Выход из игры...");
                            break;

                        default:
                            Console.WriteLine("Неизвестная команда.");
                            break;
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"[Ошибка ввода] {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"[Ошибка операции] {ex.Message}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("[Ошибка] Введите корректное целое число.");
                }
            }
        }

        static int ReadInt()
        {
            return int.Parse(Console.ReadLine());
        }
    }
}
