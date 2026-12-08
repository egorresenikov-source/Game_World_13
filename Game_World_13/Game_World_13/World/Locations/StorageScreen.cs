using System;
using System.Collections.Generic;
using System.Linq;
using Game_World_13.Core;
using Game_World_13.Mechanics.Item;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.World.Locations
{
    // Обыск зоны: хранилища и то, что лежит открыто.
    public static class StorageScreen
    {
        public static void Show(PlayerCharacter c, Zone zone)
        {
            while (true)
            {
                Console.Clear();
                ConsoleUI.WriteHeader($"Обыск: {zone.Name}");
                Console.WriteLine($"  Свободно веса: {c.FreeWeight:0.##} кг");
                Console.WriteLine();

                var fixtures = zone.Contents.Where(i => i.IsFixed).ToList();
                var loose = zone.Contents.Where(i => !i.IsFixed).ToList();
                var flat = new List<ItemData>();

                if (fixtures.Count > 0)
                {
                    ConsoleUI.WriteLineColored("  Хранилища:", ConsoleColor.Cyan);
                    foreach (var f in fixtures)
                    {
                        flat.Add(f);
                        string fill = f.Contents.Count == 0
                            ? "пусто"
                            : $"{f.ContentsWeight:0.##}/{f.PocketCapacity:0.##} кг";
                        Console.WriteLine($"    {flat.Count}. {f.Name} — {fill}");
                    }
                    Console.WriteLine();
                }

                if (loose.Count > 0)
                {
                    ConsoleUI.WriteLineColored("  Лежит открыто:", ConsoleColor.Cyan);
                    foreach (var item in loose)
                    {
                        flat.Add(item);
                        string qty = item.Quantity > 1 ? $" x{item.Quantity}" : "";
                        Console.WriteLine($"    {flat.Count}. {item.Name}{qty} — {item.TotalWeight:0.##} кг");
                    }
                    Console.WriteLine();
                }

                if (flat.Count == 0)
                {
                    ConsoleUI.WriteLineColored("  Больше ничего нет.", ConsoleColor.DarkGray);
                    ConsoleUI.Pause();
                    return;
                }

                int pick = ConsoleUI.ReadInt("Открыть / взять (0 — назад)", 0, flat.Count);
                if (pick == 0) return;

                var chosen = flat[pick - 1];
                if (chosen.IsFixed) OpenContainer(c, chosen);
                else TakeFrom(c, zone.Contents, chosen);
            }
        }

        private static void OpenContainer(PlayerCharacter c, ItemData box)
        {
            while (true)
            {
                Console.Clear();
                ConsoleUI.WriteHeader(box.Name);

                Console.WriteLine($"  Занято: {box.ContentsWeight:0.##} / {box.PocketCapacity:0.##} кг");
                Console.WriteLine($"  Принимает: до {ItemSizeNames.GetName(box.MaxItemSize)}");

                if (box.AllowedCategories.Count > 0)
                    Console.WriteLine("  Только: " + string.Join(", ",
                        box.AllowedCategories.Select(ItemCategoryNames.GetName)));

                Console.WriteLine();

                if (box.Contents.Count == 0)
                    ConsoleUI.WriteLineColored("  (пусто)", ConsoleColor.DarkGray);
                else
                    for (int i = 0; i < box.Contents.Count; i++)
                    {
                        var item = box.Contents[i];
                        string qty = item.Quantity > 1 ? $" x{item.Quantity}" : "";
                        Console.WriteLine($"    {i + 1}. {item.Name}{qty} — {item.TotalWeight:0.##} кг");
                    }

                Console.WriteLine();
                int choice = ConsoleUI.ShowMenu("Действие", new[] { "Взять", "Положить", "Назад" });
                if (choice == 2) return;

                if (choice == 0)
                {
                    if (box.Contents.Count == 0)
                    {
                        ConsoleUI.WriteLineColored("  Пусто.", ConsoleColor.DarkGray);
                        ConsoleUI.Pause();
                        continue;
                    }

                    int pick = ConsoleUI.ReadInt("Что взять (0 — отмена)", 0, box.Contents.Count);
                    if (pick == 0) continue;

                    TakeFrom(c, box.Contents, box.Contents[pick - 1]);
                }
                else
                {
                    PutInto(c, box);
                }
            }
        }

        // Забрать из зоны или ящика к себе.
        private static void TakeFrom(PlayerCharacter c, List<ItemData> source, ItemData item)
        {
            int maxByWeight = item.Weight > 0
                ? (int)Math.Floor(c.FreeWeight / item.Weight)
                : item.Quantity;

            int max = Math.Min(item.Quantity, Math.Max(0, maxByWeight));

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
            if (item.Quantity <= 0) source.Remove(item);

            ConsoleUI.WriteLineColored($"  Взято: {item.Name} x{count}", ConsoleColor.Green);
            ConsoleUI.Pause();
        }

        // Положить своё в хранилище.
        private static void PutInto(PlayerCharacter c, ItemData box)
        {
            Console.Clear();
            ConsoleUI.WriteHeader($"Положить в: {box.Name}");
            Console.WriteLine($"  Свободно в хранилище: {box.FreeSpace:0.##} кг");
            Console.WriteLine();

            var candidates = c.Inventory.Items
                .Where(i => !i.IsFixed && box.Accepts(i) && i.TotalWeight <= box.FreeSpace + 0.0001)
                .ToList();

            if (candidates.Count == 0)
            {
                ConsoleUI.WriteLineColored("  Нечего сюда положить.", ConsoleColor.DarkYellow);
                ConsoleUI.Pause();
                return;
            }

            string[] options = candidates
                .Select(i => $"{i.Name} x{i.Quantity} — {i.TotalWeight:0.##} кг")
                .Concat(new[] { "Отмена" })
                .ToArray();

            int choice = ConsoleUI.ShowMenu("Что положить", options);
            if (choice == candidates.Count) return;

            var chosen = candidates[choice];

            int max = chosen.Weight > 0
                ? Math.Min(chosen.Quantity, (int)Math.Floor(box.FreeSpace / chosen.Weight))
                : chosen.Quantity;

            if (max <= 0)
            {
                ConsoleUI.WriteLineColored("  Не влезает.", ConsoleColor.Red);
                ConsoleUI.Pause();
                return;
            }

            int count = ConsoleUI.ReadInt("Сколько (0 — отмена)", 0, max);
            if (count == 0) return;

            var moved = c.Inventory.Extract(chosen.Id, count);
            int total = 0;

            foreach (var m in moved)
            {
                total += m.Quantity;

                var existing = m.Stackable
                    ? box.Contents.FirstOrDefault(x => x.Id == m.Id && x.Durability == m.Durability)
                    : null;

                if (existing != null) existing.Quantity += m.Quantity;
                else box.Contents.Add(m);
            }

            ConsoleUI.WriteLineColored($"  Уложено: {chosen.Name} x{total}", ConsoleColor.Green);
            ConsoleUI.Pause();
        }
    }
}