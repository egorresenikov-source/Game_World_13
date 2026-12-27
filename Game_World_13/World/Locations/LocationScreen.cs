using System;
using System.Linq;
using Game_World_13.Core;
using Game_World_13.Mechanics.Economy;
using Game_World_13.Mechanics.Equipment;
using Game_World_13.Mechanics.HP;
using Game_World_13.Mechanics.Inventory;
using Game_World_13.Mechanics.Level_Player.Character;
using Game_World_13.Players;
using Game_World_13.World.Objects;

namespace Game_World_13.World.Locations
{
    public static class LocationScreen
    {
        public static void Show(PlayerCharacter c)
        {
            while (true)
            {
                var location = c.CurrentLocation;
                var zone = c.CurrentZone;
                if (location == null || zone == null) return;

                Console.Clear();

                string title = string.IsNullOrEmpty(zone.Name)
                    ? location.Name
                    : $"{location.Name} — {zone.Name}";

                ConsoleUI.WriteHeader(title);

                if (location.ShowTime)
                    Console.WriteLine($"  {GameTime.Clock(c)}");

                Console.WriteLine($"  HP: {c.HP}/{c.MaxHP}   Сытость: {c.Hunger}   Вода: {c.Thirst}   Усталость: {c.Fatigue}");
                Console.WriteLine($"  Вес: {c.CurrentWeight:0.##}/{c.GetMaxCarryWeight():0.##} кг   Кошелёк: {Currency.Format(c.Credits)}");

                string? power = BunkerSystem.PowerLine(location);
                if (power != null) Console.WriteLine($"  {power}");

                string? airlock = BunkerSystem.AirlockLine(location);
                if (airlock != null) Console.WriteLine($"  {airlock}");

                Console.WriteLine();
                ConsoleUI.WriteLineColored($"  {zone.Description}", ConsoleColor.Gray);
                Console.WriteLine();

                if (c.IsOverloaded())
                    ConsoleUI.WriteLineColored("  ПЕРЕГРУЗ", ConsoleColor.Red);

                Console.WriteLine();
                var actions = new List<string>
                {
                    "Обыскать зону",
                    "Перейти в другую зону",
                    "Инвентарь",
                    "Экипировка",
                    "Лист персонажа",
                    "Ждать (1 час)",
                    "Отдохнуть (8 часов)",
                    "Сохранить игру",
                    "Выйти в главное меню"
                };

                bool hasSystems = BunkerSystem.All(location).Any();
                if (hasSystems) actions.Insert(1, "Системы бункера");

                int choice = ConsoleUI.ShowMenu("Действие", actions.ToArray());

                if (hasSystems && choice == 1)
                {
                    MachineScreen.Show(c, location);
                    choice = -1;                 // дальше только проверка смерти
                }
                else if (hasSystems && choice > 1) choice--;

                switch (choice)
                {
                    case 0: StorageScreen.Show(c, zone); break;
                    case 1: Move(c, location); break;
                    case 2: InventoryScreen.Show(c); break;
                    case 3: EquipmentScreen.Show(c); break;
                    case 4:
                        Console.Clear();
                        CharacterCreator.ShowSummary(c);
                        ConsoleUI.Pause();
                        break;
                    case 5: GameTime.Advance(c, TimeCost.Wait); break;
                    case 6: Rest(c, zone); break;
                    case 7: SaveScreen.Save(c); break;
                    case 8:
                        {
                            if (ShellState.CursedSession) ShellState.Crash();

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
                    ConsoleUI.Pause();
                    return;
                }
            }
        }

        private static void Move(PlayerCharacter c, Location location)
        {
            var options = location.Zones
                .Select(z => z.Id == c.CurrentZoneId ? $"{z.Name} (ты здесь)" : z.Name)
                .Concat(new[] { "Отмена" })
                .ToArray();

            int choice = ConsoleUI.ShowMenu("Куда идти", options);
            if (choice == location.Zones.Count) return;
            if (location.Zones[choice].Id == c.CurrentZoneId) return;

            c.CurrentZoneId = location.Zones[choice].Id;
            GameTime.Advance(c, TimeCost.MoveBetweenZones);
        }

        private static void Rest(PlayerCharacter c, Zone zone)
        {
            if (!zone.IsSafe)
            {
                ConsoleUI.WriteLineColored("  Здесь нельзя лечь. Нужно безопасное место.", ConsoleColor.DarkYellow);
                ConsoleUI.Pause();
                return;
            }

            GameTime.Sleep(c, TimeCost.Sleep);
            ConsoleUI.WriteLineColored("  Ты проснулся.", ConsoleColor.DarkGray);
            ConsoleUI.Pause();
        }
    }
}