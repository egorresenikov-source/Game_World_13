using Game_World_13.Core;
using Game_World_13.Mechanics.Level_Player.Character;
using Game_World_13.Mechanics.Economy;
using Game_World_13.Mechanics.Inventory;
using Game_World_13.Mechanics.HP;
using Game_World_13.Mechanics.Hunger;
using Game_World_13.Mechanics.Thirst;
using Game_World_13.Players;
using Game_World_13.World.Locations;
using Game_World_13.Mechanics.Equipment;
using System;

// TODO: Чистка кода... Потом, но важно, что просто пипец... По факту... Ооооооочень долгий и самый далёкий ящик... Лично сделать нет времени и сил, поэтому запрягу второго разработчика... :)

namespace Game_World_13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "Game World 13";

            bool running = true;
            MetaState.EnsureExists();
            BootSequence.Play();
            while (running)
            {
                Console.Clear();
                int choice = ConsoleUI.ShowMenuLive("GAME WORLD 13", new[]
{
                    "Новая игра",
                    "Загрузить игру",
                    "Об игре",
                    "Выход"
                }, ShellState.UiCorruption);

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
                        if (ShellState.CursedSession) ShellState.Crash();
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

                if (character == null)
                {
                    if (ShellState.CursedSession) return;   // назад в главное меню
                    continue;
                }

                GameStart.Setup(character);
                LocationScreen.Show(character);
                return;
            }
        }

        // Временный хаб. Станет основой игрового цикла.
        static void GameHub(PlayerCharacter c)
        {
            while (true)
            {
                Console.Clear();
                ConsoleUI.WriteHeader($"{c.Name} — стоянка");

                Console.WriteLine($"  HP: {c.HP}/{c.MaxHP}   Сытость: {c.Hunger}   Вода: {c.Thirst}   Усталость: {c.Fatigue}");
                Console.WriteLine($"  Вес: {c.CurrentWeight:0.##}/{c.GetMaxCarryWeight():0.##} кг   Кошелёк: {Currency.Format(c.Credits)}");
                Console.WriteLine();

                if (HungerSystem.IsStarving(c))
                    ConsoleUI.WriteLineColored("  Голод. СИЛ и ЛОВ снижены, здоровье уходит.", ConsoleColor.Red);
                if (ThirstSystem.IsDehydrated(c))
                    ConsoleUI.WriteLineColored("  Обезвоживание. ТЕХ и ВОЛ снижены, здоровье уходит.", ConsoleColor.Red);
                if (c.Fatigue >= 100)
                    ConsoleUI.WriteLineColored("  Истощение. Все характеристики снижены.", ConsoleColor.Red);

                Console.WriteLine();
                int choice = ConsoleUI.ShowMenu("Действие", new[]
{
                    "Инвентарь",
                    "Экипировка",
                    "Лист персонажа",
                    "Ждать (1 час)",
                    "Отдохнуть (8 часов)",
                    "Сохранить игру",
                    "Выйти в главное меню"
                });

                switch (choice)
                {
                    case 1: EquipmentScreen.Show(c); break;
                    case 2:
                        Console.Clear();
                        CharacterCreator.ShowSummary(c);
                        ConsoleUI.Pause();
                        break;
                    case 3: GameTime.Advance(c, 1); break;
                    case 4: GameTime.Sleep(c, 8); break;
                    case 5: SaveScreen.Save(c); break;
                    case 6:
                        {
                            int save = ConsoleUI.ShowMenu("Сохранить перед выходом?", new[] { "Да", "Нет" });
                            if (save == 0) SaveScreen.Save(c);
                            return;
                        }
                }

                if (HealthSystem.IsDead(c))
                {
                    Console.Clear();
                    ConsoleUI.WriteHeader("Смерть");
                    ConsoleUI.WriteLineColored($"  {c.Name} не выжил.", ConsoleColor.DarkRed);
                    ConsoleUI.WriteLineColored("  Экран смерти и последствия будут добавлены позже.", ConsoleColor.DarkGray);
                    ConsoleUI.Pause();
                    return;
                }
            }
        }

        static void LoadGame()
        {
            PlayerCharacter? c = SaveScreen.LoadMenu();
            if (c != null) LocationScreen.Show(c);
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
// Любителям покопаться в чужом коде посвещается....................................................................................... А что вы ожидали? Нефиг лазить там где не надо... Знаем таких уникальных.
