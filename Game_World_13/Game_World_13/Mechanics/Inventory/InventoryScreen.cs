using System;
using System.Collections.Generic;
using System.Linq;
using Game_World_13.Core;
using Game_World_13.Mechanics.Item;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.Mechanics.Inventory
{
    public static class InventoryScreen
    {
        public static void Show(PlayerCharacter c)
        {
            while (true)
            {
                Console.Clear();
                ConsoleUI.WriteHeader("Инвентарь");

                double cap = c.GetMaxCarryWeight();
                double cur = c.CurrentWeight;

                Console.WriteLine($"  Вес: {cur:0.##} / {cap:0.##} кг   (свободно {cap - cur:0.##} кг)");
                if (c.IsOverloaded())
                    ConsoleUI.WriteLineColored("  ПЕРЕГРУЗ", ConsoleColor.Red);
                Console.WriteLine();

                if (c.Inventory.Items.Count == 0)
                {
                    ConsoleUI.WriteLineColored("  Пусто.", ConsoleColor.DarkGray);
                    ConsoleUI.Pause();
                    return;
                }

                // Плоский список для нумерации + вывод по категориям
                var flat = new List<ItemData>();
                var groups = c.Inventory.Items.GroupBy(i => i.Category).OrderBy(g => g.Key);

                foreach (var g in groups)
                {
                    ConsoleUI.WriteLineColored($"  [{ItemCategoryNames.GetName(g.Key)}]", ConsoleColor.Cyan);
                    foreach (var item in g)
                    {
                        flat.Add(item);
                        string qty = item.Quantity > 1 ? $" x{item.Quantity}" : "";
                        Console.WriteLine($"    {flat.Count}. {item.Name}{qty} — {item.TotalWeight:0.##} кг");
                    }
                    Console.WriteLine();
                }

                int pick = ConsoleUI.ReadInt("Предмет (0 — назад)", 0, flat.Count);
                if (pick == 0) return;

                ItemAction(c, flat[pick - 1]);
            }
        }

        private static void ItemAction(PlayerCharacter c, ItemData item)
        {
            Console.Clear();
            ConsoleUI.WriteHeader(item.Name);

            Console.WriteLine($"  Категория:  {ItemCategoryNames.GetName(item.Category)}");
            Console.WriteLine($"  Количество: {item.Quantity}");
            Console.WriteLine($"  Вес:        {item.Weight:0.##} кг/шт — {item.TotalWeight:0.##} кг всего");
            Console.WriteLine();
            Console.WriteLine($"  {item.Description}");
            Console.WriteLine();

            var options = new List<string>();
            if (ItemUse.IsUsable(item.Id)) options.Add("Использовать");
            options.Add("Выбросить");
            options.Add("Назад");

            int choice = ConsoleUI.ShowMenu("Действие", options.ToArray());
            string action = options[choice];

            if (action == "Назад") return;

            if (action == "Использовать")
            {
                string? block = ItemUse.Check(c, item.Id);
                if (block != null)
                {
                    ConsoleUI.WriteLineColored($"  {block}", ConsoleColor.DarkYellow);
                    ConsoleUI.Pause();
                    return;
                }

                string result = ItemUse.Use(c, item.Id);
                ConsoleUI.WriteLineColored($"  {item.Name}: {result}", ConsoleColor.Green);
                ConsoleUI.Pause();
                return;
            }

            // Выбросить
            int count = ConsoleUI.ReadInt("Сколько выбросить (0 — отмена)", 0, item.Quantity);
            if (count == 0) return;

            int removed = c.Inventory.Remove(item.Id, count);
            ConsoleUI.WriteLineColored($"  Выброшено: {item.Name} x{removed}", ConsoleColor.DarkYellow);
            ConsoleUI.Pause();
        }
    }
}