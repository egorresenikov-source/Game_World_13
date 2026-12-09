using System.Collections.Generic;
using System.Linq;
using Game_World_13.Data;
using Game_World_13.Mechanics.Item;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.Mechanics.Weapon
{
    // Обращение с обоймами и оружием. Боя пока нет — только снаряжение.
    public static class WeaponSystem
    {
        // Какая обойма какими патронами заряжается.
        private static readonly Dictionary<string, string> MagAmmo = new()
        {
            ["mag_9mm"] = "ammo_9mm"
        };

        public static bool IsMagazine(ItemData item) => item.Category == ItemCategory.Magazine;

        public static bool IsFirearm(ItemData item)
            => item.AllowedCategories.Contains(ItemCategory.Magazine);

        public static int RoundsIn(ItemData item) => item.Contents.Sum(i => i.Quantity);

        public static int MagazineCapacity(ItemData mag)
        {
            if (!MagAmmo.TryGetValue(mag.Id, out string? ammoId)) return 0;
            double w = ItemDatabase.Get(ammoId).Weight;
            return w > 0 ? (int)System.Math.Round(mag.PocketCapacity / w) : 0;
        }

        // Приписка для списка инвентаря.
        public static string Status(ItemData item)
        {
            if (IsMagazine(item))
                return $" [{RoundsIn(item)}/{MagazineCapacity(item)}]";

            if (IsFirearm(item))
            {
                var mag = item.Contents.FirstOrDefault();
                return mag == null ? " [без обоймы]" : $" [{RoundsIn(mag)} патр.]";
            }

            return "";
        }

        private static void MergeInto(ItemData container, ItemData item)
        {
            var existing = item.Stackable
                ? container.Contents.FirstOrDefault(x => x.Id == item.Id && x.Durability == item.Durability)
                : null;

            if (existing != null) existing.Quantity += item.Quantity;
            else container.Contents.Add(item);
        }

        // Набить обойму патронами из инвентаря.
        public static string LoadMagazine(PlayerCharacter c, ItemData mag)
        {
            if (!MagAmmo.TryGetValue(mag.Id, out string? ammoId))
                return "Неизвестный тип обоймы.";

            var proto = ItemDatabase.Get(ammoId);

            if (!mag.Accepts(proto))
                return "Эта обойма не принимает такие патроны.";

            int fit = (int)System.Math.Floor((mag.FreeSpace + 0.0001) / proto.Weight);
            if (fit <= 0) return "Обойма уже полная.";

            int have = c.Inventory.CountOf(ammoId);
            if (have <= 0) return $"Нет патронов: {proto.Name}.";

            int take = System.Math.Min(fit, have);
            var moved = c.Inventory.Extract(ammoId, take);

            int total = 0;
            foreach (var m in moved)
            {
                total += m.Quantity;
                MergeInto(mag, m);
            }

            return $"Заряжено {total} патр. В обойме {RoundsIn(mag)}/{MagazineCapacity(mag)}.";
        }

        // Высыпать патроны из обоймы в инвентарь.
        public static string UnloadMagazine(PlayerCharacter c, ItemData mag)
        {
            if (mag.Contents.Count == 0) return "Обойма пуста.";

            var rounds = mag.Contents.ToList();
            mag.Contents.Clear();

            int placed = 0;
            foreach (var r in rounds)
            {
                int got = c.Inventory.Add(r);
                placed += got;

                // Что не влезло — осталось в обойме
                if (got < r.Quantity) mag.Contents.Add(r.Clone(r.Quantity - got));
            }

            if (placed == 0) return "Некуда высыпать патроны.";
            return $"Высыпано {placed} патр. В обойме осталось {RoundsIn(mag)}.";
        }

        // Вставить обойму в оружие.
        public static string InsertMagazine(PlayerCharacter c, ItemData gun, ItemData mag)
        {
            if (!IsFirearm(gun)) return "В это нельзя вставить обойму.";
            if (gun.Contents.Count > 0) return "В оружии уже есть обойма.";
            if (!gun.Accepts(mag)) return "Эта обойма не подходит.";
            if (mag.TotalWeight > gun.FreeSpace + 0.0001) return "Не влезает.";

            if (!c.Inventory.ExtractInstance(mag)) return "Обойма не найдена.";

            gun.Contents.Add(mag);
            return $"Обойма вставлена. Готово {RoundsIn(mag)} патр.";
        }

        // Извлечь обойму из оружия.
        public static string EjectMagazine(PlayerCharacter c, ItemData gun)
        {
            if (gun.Contents.Count == 0) return "Обоймы нет.";

            var mag = gun.Contents[0];
            gun.Contents.RemoveAt(0);

            if (c.Inventory.Add(mag) == 0)
            {
                gun.Contents.Add(mag);   // откат
                return "Некуда деть обойму.";
            }

            return $"Обойма извлечена. В ней {RoundsIn(mag)} патр.";
        }
    }
}