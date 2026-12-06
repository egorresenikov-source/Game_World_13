using System;
using System.Collections.Generic;
using System.Linq;
using Game_World_13.Core;
using Game_World_13.Mechanics.Item;
using Game_World_13.Mechanics.Level_Player.Character;
using Game_World_13.Mechanics.Craft;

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

                        // Состояние прочности
                        string state = "";
                        if (item.IsBroken)
                            state = " [СЛОМАНО]";
                        else if (item.HasDurability && item.Durability < item.MaxDurability)
                            state = $" [{item.Durability}/{item.MaxDurability}]";

                        Console.WriteLine($"    {flat.Count}. {item.Name}{qty} — {item.TotalWeight:0.##} кг{state}");
                    }
                    Console.WriteLine();
                }

                int pick = ConsoleUI.ReadInt("Предмет (0 — назад)", 0, flat.Count);
                if (pick == 0) return;

                ItemAction(c, flat[pick - 1]);
            }
        }

        // Версия инвентаря 0.0.6
        private static void ItemAction(PlayerCharacter c, ItemData item)
        {
            Console.Clear();
            ConsoleUI.WriteHeader(item.Name);

            Console.WriteLine($"  Категория:  {ItemCategoryNames.GetName(item.Category)}");
            Console.WriteLine($"  Количество: {item.Quantity}");
            Console.WriteLine($"  Вес:        {item.Weight:0.##} кг/шт — {item.TotalWeight:0.##} кг всего");

            if (item.HasDurability)
                Console.WriteLine($"  Прочность:  {item.Durability}/{item.MaxDurability}");

            Console.WriteLine();
            Console.WriteLine($"  {item.Description}");
            Console.WriteLine();

            var options = new List<string>();
            if (ItemUse.IsUsable(item.Id)) options.Add("Использовать");
            if (RepairSystem.CanRepair(c, item)) options.Add("Починить");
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

            if (action == "Починить")
            {
                RepairMenu(c, item);
                return;
            }

            // Выбросить
            int count = ConsoleUI.ReadInt("Сколько выбросить (0 — отмена)", 0, item.Quantity);
            if (count == 0) return;

            int removed = c.Inventory.Remove(item.Id, count);
            ConsoleUI.WriteLineColored($"  Выброшено: {item.Name} x{removed}", ConsoleColor.DarkYellow);
            ConsoleUI.Pause();
        }

        // Начальная версия ремонта.
        private static void RepairMenu(PlayerCharacter c, ItemData item)
        {
            Console.Clear();
            ConsoleUI.WriteHeader($"Ремонт: {item.Name}");

            Console.WriteLine($"  Прочность: {item.Durability}/{item.MaxDurability}");
            Console.WriteLine("  Нужна заплатка (тряпка или бинт) и иголка.");
            Console.WriteLine();

            var materials = new List<(string Id, string Name)>();
            if (c.Inventory.Has("rags")) materials.Add(("rags", "Тряпка (+25)"));
            if (c.Inventory.Has("bandage")) materials.Add(("bandage", "Бинт (+15)"));
            materials.Add(("", "Отмена"));

            string[] options = materials.Select(m => m.Name).ToArray();
            int choice = ConsoleUI.ShowMenu("Выбор материала", options);

            var selected = materials[choice];
            if (selected.Id == "") return;

            string result = RepairSystem.RepairClothing(c, item.Id, selected.Id);
            ConsoleUI.WriteLineColored($"  {result}",
                result.StartsWith("Заплатка") ? ConsoleColor.Green : ConsoleColor.DarkYellow);
            ConsoleUI.Pause();
        }
    }
}