using System;
using System.Collections.Generic;
using System.Linq;
using Game_World_13.Core;
using Game_World_13.Mechanics.Craft;
using Game_World_13.Mechanics.Equipment;
using Game_World_13.Mechanics.Item;
using Game_World_13.Mechanics.Level_Player.Character;
using Game_World_13.Mechanics.Weapon;
using Game_World_13.Mechanics.HP;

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

                var slotOf = new Dictionary<ItemData, EquipmentSlot>();
                foreach (var (slot, item) in c.Equipment.GetAll())
                    slotOf[item] = slot;

                var flat = new List<ItemData>();

                void PrintDeep(List<ItemData> items, int indent)
                {
                    foreach (var item in items)
                    {
                        flat.Add(item);
                        PrintItem(flat.Count, item, indent);

                        if (item.Contents.Count > 0)
                        {
                            ConsoleUI.WriteLineColored(
                                new string(' ', indent + 6) + $"внутри «{item.Name}»:",
                                ConsoleColor.DarkGray);
                            PrintDeep(item.Contents, indent + 2);
                        }
                    }
                }

                foreach (var container in c.Inventory.Containers)
                {
                    string where = slotOf.TryGetValue(container, out var s)
                        ? EquipmentSlotNames.GetName(s)
                        : "Надето";

                    string filter = container.AllowedCategories.Count > 0
                        ? "  [только: " + string.Join(", ", container.AllowedCategories.Select(ItemCategoryNames.GetName)) + "]"
                        : "";

                    ConsoleUI.WriteLineColored(
                        $"  {where}: {container.Name} — {container.ContentsWeight:0.##}/{container.PocketCapacity:0.##} кг{filter}",
                        ConsoleColor.Cyan);
                    ConsoleUI.WriteLineColored(
                        $"    вмещает до: {ItemSizeNames.GetName(container.MaxItemSize)}",
                        ConsoleColor.DarkGray);

                    if (container.Contents.Count == 0)
                        ConsoleUI.WriteLineColored("    (пусто)", ConsoleColor.DarkGray);

                    PrintDeep(container.Contents, 0);
                    Console.WriteLine();
                }

                ConsoleUI.WriteLineColored("  В руках (2 слота)", ConsoleColor.Cyan);
                var hands = c.Inventory.InHands;
                if (hands.Count == 0)
                    ConsoleUI.WriteLineColored("    (свободны)", ConsoleColor.DarkGray);
                PrintDeep(hands, 0);
                Console.WriteLine();

                if (flat.Count == 0)
                    ConsoleUI.WriteLineColored("  Нечего нести.", ConsoleColor.DarkGray);

                int pick = ConsoleUI.ReadInt("Предмет (0 — назад)", 0, flat.Count);
                if (pick == 0) return;

                ItemAction(c, flat[pick - 1]);

                if (HealthSystem.IsDead(c)) return;
            }
        }

        private static void PrintItem(int index, ItemData item, int indent)
        {
            string pad = new string(' ', indent);
            string qty = item.Quantity > 1 ? $" x{item.Quantity}" : "";

            string state = "";
            if (item.IsBroken) state = " [СЛОМАНО]";
            else if (item.HasDurability && item.Durability < item.MaxDurability)
                state = $" [{item.Durability}/{item.MaxDurability}]";

            string ammo = WeaponSystem.Status(item);

            Console.WriteLine($"    {pad}{index}. {item.Name}{qty}{ammo} — {item.TotalWeight:0.##} кг{state}");
        }

        private static void ItemAction(PlayerCharacter c, ItemData item)
        {
            Console.Clear();
            ConsoleUI.WriteHeader(item.Name);

            Console.WriteLine($"  Категория:  {ItemCategoryNames.GetName(item.Category)}");
            Console.WriteLine($"  Количество: {item.Quantity}");
            Console.WriteLine($"  Вес:        {item.Weight:0.##} кг/шт — {item.TotalWeight:0.##} кг всего");

            if (item.HasDurability)
                Console.WriteLine($"  Прочность:  {item.Durability}/{item.MaxDurability}");

            if (WeaponSystem.IsMagazine(item))
                Console.WriteLine($"  Патронов:   {WeaponSystem.RoundsIn(item)}/{WeaponSystem.MagazineCapacity(item)}");

            if (WeaponSystem.IsFirearm(item))
            {
                var mag = item.Contents.FirstOrDefault();
                Console.WriteLine(mag == null
                    ? "  Обойма:     нет"
                    : $"  Обойма:     {mag.Name}, {WeaponSystem.RoundsIn(mag)} патр.");
            }

            Console.WriteLine();
            Console.WriteLine($"  {item.Description}");
            Console.WriteLine();

            var options = new List<string>();
            if (ItemUse.IsUsable(item.Id)) options.Add("Использовать");
            if (item.CanEquip) options.Add("Надеть");
            if (WeaponSystem.IsMagazine(item)) options.Add("Зарядить обойму");
            if (WeaponSystem.IsMagazine(item)) options.Add("Разрядить обойму");
            if (WeaponSystem.IsFirearm(item)) options.Add("Вставить обойму");
            if (WeaponSystem.IsFirearm(item)) options.Add("Извлечь обойму");
            if (RepairSystem.CanRepair(c, item)) options.Add("Починить");
            if (c.Inventory.Containers.Count > 0) options.Add("Переложить");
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
                GameTime.Advance(c, TimeCost.UseItem);
                ConsoleUI.WriteLineColored($"  {item.Name}: {result}", ConsoleColor.Green);
                ConsoleUI.Pause();
                return;
            }

            if (action == "Надеть")
            {
                bool ok = c.TryEquip(item);
                if (ok) GameTime.Advance(c, TimeCost.EquipItem);
                ConsoleUI.WriteLineColored(ok ? $"  Надето: {item.Name}" : "  Не удалось надеть.",
                    ok ? ConsoleColor.Green : ConsoleColor.Red);
                ConsoleUI.Pause();
                return;
            }

            if (action == "Зарядить обойму")
            {
                Report(c, WeaponSystem.LoadMagazine(c, item), TimeCost.LoadMagazine);
                return;
            }

            if (action == "Разрядить обойму")
            {
                Report(c, WeaponSystem.UnloadMagazine(c, item), TimeCost.UnloadMagazine);
                return;
            }

            if (action == "Извлечь обойму")
            {
                Report(c, WeaponSystem.EjectMagazine(c, item), TimeCost.EjectMagazine);
                return;
            }

            if (action == "Вставить обойму")
            {
                InsertMagMenu(c, item);
                return;
            }

            if (action == "Починить") { RepairMenu(c, item); return; }
            if (action == "Переложить") { MoveMenu(c, item); return; }

            // Выбросить — падает в текущую зону
            int count = ConsoleUI.ReadInt("Сколько выбросить (0 — отмена)", 0, item.Quantity);
            if (count == 0) return;

            var dropped = c.Inventory.Extract(item.Id, count);
            var zone = c.CurrentZone;

            int total = 0;
            foreach (var d in dropped)
            {
                total += d.Quantity;
                if (zone == null) continue;

                var existing = d.Stackable
                    ? zone.Contents.FirstOrDefault(z => z.Id == d.Id && z.Durability == d.Durability)
                    : null;

                if (existing != null) existing.Quantity += d.Quantity;
                else zone.Contents.Add(d);
            }

            if (zone == null)
                ConsoleUI.WriteLineColored("  Негде оставить — предмет потерян.", ConsoleColor.Red);
            else
            {
                GameTime.Advance(c, TimeCost.DropItem);
                ConsoleUI.WriteLineColored($"  Выброшено: {item.Name} x{total}", ConsoleColor.DarkYellow);
            }

            ConsoleUI.Pause();
        }

        private static void Report(PlayerCharacter c, string message, int cost)
        {
            bool good = message.StartsWith("Заряжено")
                     || message.StartsWith("Высыпано")
                     || message.StartsWith("Обойма вставлена")
                     || message.StartsWith("Обойма извлечена");

            if (good) GameTime.Advance(c, cost);

            ConsoleUI.WriteLineColored($"  {message}", good ? ConsoleColor.Green : ConsoleColor.DarkYellow);
            ConsoleUI.Pause();
        }

        private static void InsertMagMenu(PlayerCharacter c, ItemData gun)
        {
            Console.Clear();
            ConsoleUI.WriteHeader($"Вставить обойму: {gun.Name}");

            if (gun.Contents.Count > 0)
            {
                ConsoleUI.WriteLineColored("  Сначала извлеки текущую обойму.", ConsoleColor.DarkYellow);
                ConsoleUI.Pause();
                return;
            }

            var mags = c.Inventory.LooseItems()
            .Where(i => WeaponSystem.IsMagazine(i) && gun.Accepts(i))
            .ToList();

            if (mags.Count == 0)
            {
                ConsoleUI.WriteLineColored("  Подходящих обойм нет.", ConsoleColor.DarkGray);
                ConsoleUI.Pause();
                return;
            }

            string[] options = mags
                .Select(m => $"{m.Name} — {WeaponSystem.RoundsIn(m)}/{WeaponSystem.MagazineCapacity(m)} патр.")
                .Concat(new[] { "Отмена" })
                .ToArray();

            int choice = ConsoleUI.ShowMenu("Какую", options);
            if (choice == mags.Count) return;

            Report(c, WeaponSystem.InsertMagazine(c, gun, mags[choice]), TimeCost.InsertMagazine);
        }

        private static void MoveMenu(PlayerCharacter c, ItemData item)
        {
            Console.Clear();
            ConsoleUI.WriteHeader($"Переложить: {item.Name}");

            var targets = c.Inventory.Containers
                .Where(x => x.Accepts(item))
                .ToList();

            if (targets.Count == 0)
            {
                ConsoleUI.WriteLineColored("  Нет карманов, которые примут этот предмет.", ConsoleColor.DarkYellow);
                ConsoleUI.Pause();
                return;
            }

            string[] options = targets
                .Select(x => $"{x.Name} — свободно {x.FreeSpace:0.##} кг")
                .Concat(new[] { "Отмена" })
                .ToArray();

            int choice = ConsoleUI.ShowMenu("Куда", options);
            if (choice == targets.Count) return;

            bool ok = c.Inventory.AddToContainer(item, targets[choice]);
            if (ok) GameTime.Advance(c, TimeCost.MoveItem);
            ConsoleUI.WriteLineColored(
                ok ? $"  Переложено в: {targets[choice].Name}" : "  Я не могу положить сюда.",
                ok ? ConsoleColor.Green : ConsoleColor.Red);
            ConsoleUI.Pause();
        }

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
            bool patched = result.StartsWith("Заплатка");
            if (patched) GameTime.Advance(c, TimeCost.RepairClothing);

            ConsoleUI.WriteLineColored($"  {result}",
                patched ? ConsoleColor.Green : ConsoleColor.DarkYellow);
            ConsoleUI.Pause();
        }
    }
}