using Game_World_13.Core;
using Game_World_13.Mechanics.Level_Player.Character;
using System;

namespace Game_World_13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "Game World 13";

            bool running = true;
            while (running)
            {
                Console.Clear();
                int choice = ConsoleUI.ShowMenu("GAME WORLD 13", new[]
                {
                    "Новая игра",
                    "Загрузить игру",
                    "Об игре",
                    "Выход"
                });

                switch (choice)
                {
                    case 0:
                        StartNewGame();
                        break;
                    case 1:
                        LoadGame();
                        break;
                    case 2:
                        ShowAbout();
                        break;
                    case 3:
                        running = false;
                        break;
                }
            }
        }

        // Выбор метода создания персонажа
        static void StartNewGame()
        {
            while (true)
            {
                Console.Clear();
                int choice = ConsoleUI.ShowMenu("Создание персонажа", new[]
                {
            "Ручное создание",
            "Режим «Хаос» (случайная генерация)",
            "Назад"
        });

                if (choice == 2) return;

                var method = choice == 0 ? CreationMethod.Manual : CreationMethod.Chaos;
                PlayerCharacter character = CharacterCreator.Create(method);

                if (character == null) continue;   // игрок отказался — возвращаемся к выбору режима

                // TODO: эффекты черт, стартовая экипировка, обмен очков на металл, сохранение
                Console.Clear();
                ConsoleUI.WriteHeader("Персонаж принят");
                Console.WriteLine($"  {character.Name} готов к выходу.");
                Console.WriteLine();
                ConsoleUI.WriteLineColored("  Игровой мир пока в разработке.", ConsoleColor.DarkYellow);
                ConsoleUI.Pause();
                return;
            }
        }

        static void LoadGame()
        {
            Console.Clear();
            ConsoleUI.WriteHeader("Загрузка игры");
            ConsoleUI.WriteLineColored("Сохранения пока недоступны.", ConsoleColor.DarkGray);
            ConsoleUI.Pause();
        }

        static void ShowAbout()
        {
            Console.Clear();
            ConsoleUI.WriteHeader("Об игре");
            Console.WriteLine("Game World 13 — постапокалиптическая RPG.");
            Console.WriteLine("Выживание, исследования, техника, аномалии.");
            Console.WriteLine();
            ConsoleUI.WriteSeparator();
            Console.WriteLine("Механики основаны на «Своде Законов Пустоши» v1.2");
            Console.WriteLine("(переработанная версия, без настольных правил).");
            ConsoleUI.WriteSeparator();
            Console.WriteLine();
            Console.WriteLine("Проверки: характеристики + процентный шанс.");
            Console.WriteLine("Случайность: встречи, лут, события.");
            ConsoleUI.Pause();
        }

        // Временная заглушка для нереализованных разделов
        static void NotImplemented(string section)
        {
            Console.Clear();
            ConsoleUI.WriteHeader(section);
            ConsoleUI.WriteLineColored("Раздел в разработке.", ConsoleColor.DarkYellow);
            ConsoleUI.Pause();
        }
    }
}
