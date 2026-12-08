using System;
using System.Collections.Generic;
using System.Linq;
using Game_World_13.Core;
using Game_World_13.Mechanics.Item;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.Mechanics.Equipment
{
    public static class EquipmentScreen
    {
        public static void Show(PlayerCharacter c)
        {
            while (true)
            {
                Console.Clear();
                ConsoleUI.WriteHeader("Экипировка");

                Console.WriteLine($"  Вес надетого: {c.Equipment.TotalWeight:0.##} кг (не считается в грузоподъёмности)");
                Console.WriteLine();

                var slots = new List<EquipmentSlot>
                {
                    EquipmentSlot.Head,
                    EquipmentSlot.Mask,
                    EquipmentSlot.InnerTorso,
                    EquipmentSlot.OuterTorso,
                    EquipmentSlot.ArmorTorso,
                    EquipmentSlot.Legs,
                    EquipmentSlot.Socks,
                    EquipmentSlot.Feet,
                    EquipmentSlot.Back,
                    EquipmentSlot.MainHand,
                    EquipmentSlot.OffHand
                };

                var items = new List<(EquipmentSlot Slot, ItemData? Item)>();
                foreach (var slot in slots)
                {
                    items.Add((slot, c.Equipment.Get(slot)));
                }

                for (int i = 0; i < items.Count; i++)
                {
                    var (slot, item) = items[i];
                    string name = slot.ToString();
                    string status = item != null ? item.Name : "(пусто)";
                    string durability = item != null && item.HasDurability ? $" [{item.Durability}/{item.MaxDurability}]" : "";
                    Console.WriteLine($"  {i + 1}. {EquipmentSlotNames.GetName(slot),-15} {status}{durability}");
                }

                Console.WriteLine();
                int choice = ConsoleUI.ReadInt("Выберите слот (0 — назад)", 0, items.Count);
                if (choice == 0) return;

                ManageSlot(c, items[choice - 1].Slot);
            }
        }

        private static void ManageSlot(PlayerCharacter c, EquipmentSlot slot)
        {
            var current = c.Equipment.Get(slot);

            Console.Clear();
            ConsoleUI.WriteHeader(EquipmentSlotNames.GetName(slot));

            if (current != null)
            {
                Console.WriteLine($"  Надето: {current.Name}");
                if (current.HasDurability)
                    Console.WriteLine($"  Прочность: {current.Durability}/{current.MaxDurability}");
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("  Слот пуст.");
                Console.WriteLine();
            }

            var options = new List<string>();
            if (current != null) options.Add("Снять");
            options.Add("Надеть из инвентаря");
            options.Add("Назад");

            int choice = ConsoleUI.ShowMenu("Действие", options.ToArray());
            string action = options[choice];

            if (action == "Назад") return;

            if (action == "Снять")
            {
                if (!c.TryUnequip(slot))
                {
                    ConsoleUI.WriteLineColored("  Не хватает места в инвентаре.", ConsoleColor.Red);
                    ConsoleUI.Pause();
                    return;
                }
                ConsoleUI.WriteLineColored("  Предмет снят.", ConsoleColor.Green);
                ConsoleUI.Pause();
                return;
            }

            if (action == "Надеть из инвентаря")
            {
                ShowAvailableItems(c, slot);
            }
        }

        private static void ShowAvailableItems(PlayerCharacter c, EquipmentSlot slot)
        {
            Console.Clear();
            ConsoleUI.WriteHeader($"Надеть в слот: {EquipmentSlotNames.GetName(slot)}");

            var available = c.Inventory.Items.Where(i => i.Slot == slot).ToList();
            if (available.Count == 0)
            {
                ConsoleUI.WriteLineColored("  Нет подходящих предметов.", ConsoleColor.DarkGray);
                ConsoleUI.Pause();
                return;
            }

            string[] options = available
                .Select(i => $"{i.Name} ({i.TotalWeight:0.##} кг)")
                .Concat(new[] { "Отмена" })
                .ToArray();

            int choice = ConsoleUI.ShowMenu("Выберите предмет", options);
            if (choice == available.Count) return;

            var item = available[choice];
            if (c.TryEquip(item))
            {
                ConsoleUI.WriteLineColored($"  Надето: {item.Name}", ConsoleColor.Green);
            }
            else
            {
                ConsoleUI.WriteLineColored("  Не удалось надеть.", ConsoleColor.Red);
            }
            ConsoleUI.Pause();
        }
    }
}