using System;
using System.Linq;
using Game_World_13.Core;
using Game_World_13.Mechanics.Economy;
using Game_World_13.Mechanics.HP;
using Game_World_13.Mechanics.Inventory;
using Game_World_13.Mechanics.Item;
using Game_World_13.Mechanics.Level_Player.Character;
using Game_World_13.Players;
using Game_World_13.Mechanics.Equipment;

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
                    Console.WriteLine($"  День {c.Day}, {c.Hour:00}:00");

                Console.WriteLine($"  HP: {c.HP}/{c.MaxHP}   Сытость: {c.Hunger}   Вода: {c.Thirst}   Усталость: {c.Fatigue}");
                Console.WriteLine($"  Вес: {c.CurrentWeight:0.##}/{c.GetMaxCarryWeight():0.##} кг   Кошелёк: {Currency.Format(c.Credits)}");
                Console.WriteLine();
                ConsoleUI.WriteLineColored($"  {zone.Description}", ConsoleColor.Gray);
                Console.WriteLine();
               
                if (c.IsOverloaded())
                    ConsoleUI.WriteLineColored("  ПЕРЕГРУЗ", ConsoleColor.Red);

                Console.WriteLine();
                int choice = ConsoleUI.ShowMenu("Действие", new[]
{
                    "Обыскать зону",
                    "Перейти в другую зону",
                    "Инвентарь",
                    "Экипировка",
                    "Лист персонажа",
                    "Отдохнуть (8 часов)",
                    "Сохранить игру",
                    "Выйти в главное меню"
                });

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
                    case 5: Rest(c, zone); break;
                    case 6: SaveScreen.Save(c); break;
                    case 7:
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
            GameTime.Advance(c, 1);   // переход стоит часа
        }

        private static void Rest(PlayerCharacter c, Zone zone)
        {
            if (!zone.IsSafe)
            {
                ConsoleUI.WriteLineColored("  Здесь нельзя лечь. Нужно безопасное место.", ConsoleColor.DarkYellow);
                ConsoleUI.Pause();
                return;
            }

            GameTime.Sleep(c, 8);
            ConsoleUI.WriteLineColored("  Ты проснулся.", ConsoleColor.DarkGray);
            ConsoleUI.Pause();
        }

        private static void Search(PlayerCharacter c, Zone zone)
        {
            while (true)
            {
                Console.Clear();
                ConsoleUI.WriteHeader($"Обыск: {zone.Name}");

                if (zone.Contents.Count == 0)
                {
                    ConsoleUI.WriteLineColored("  Больше ничего нет.", ConsoleColor.DarkGray);
                    ConsoleUI.Pause();
                    return;
                }

                Console.WriteLine($"  Свободно веса: {c.FreeWeight:0.##} кг");
                Console.WriteLine();

                for (int i = 0; i < zone.Contents.Count; i++)
                {
                    var item = zone.Contents[i];
                    string qty = item.Quantity > 1 ? $" x{item.Quantity}" : "";
                    Console.WriteLine($"    {i + 1}. {item.Name}{qty} — {item.TotalWeight:0.##} кг");
                }

                Console.WriteLine();
                int pick = ConsoleUI.ReadInt("Взять (0 — назад)", 0, zone.Contents.Count);
                if (pick == 0) return;

                Take(c, zone, zone.Contents[pick - 1]);
            }
        }

        private static void Take(PlayerCharacter c, Zone zone, ItemData item)
        {
            int maxByWeight = item.Weight > 0
                ? (int)Math.Floor(c.FreeWeight / item.Weight)
                : item.Quantity;

            int max = Math.Min(item.Quantity, Math.Max(0, maxByWeight));

            // Если руки заняты — нужен карман, который примет именно этот предмет
            if (!c.Inventory.HandsFree && item.Weight > 0)
            {
                int maxBySpace = (int)Math.Floor(c.Inventory.FreeSpaceFor(item) / item.Weight);
                max = Math.Min(max, Math.Max(0, maxBySpace));
            }

            if (max == 0)
            {
                ConsoleUI.WriteLineColored("  Я не могу положить сюда.", ConsoleColor.Red);
                ConsoleUI.Pause();
                return;
            }

            int count = ConsoleUI.ReadInt("Сколько взять (0 — отмена)", 0, max);
            if (count == 0) return;

            var taken = item.Clone(count);
            if (!c.TryPickUpInstance(taken))
            {
                ConsoleUI.WriteLineColored("  Я не могу положить сюда.", ConsoleColor.Red);
                ConsoleUI.Pause();
                return;
            }

            item.Quantity -= count;
            if (item.Quantity <= 0) zone.Contents.Remove(item);

            ConsoleUI.WriteLineColored($"  Взято: {item.Name} x{count}", ConsoleColor.Green);
            ConsoleUI.Pause();
        }
    }
}