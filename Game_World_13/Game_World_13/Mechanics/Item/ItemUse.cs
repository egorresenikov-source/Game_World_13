using System;
using System.Collections.Generic;
using Game_World_13.Effects;
using Game_World_13.Mechanics.HP;
using Game_World_13.Mechanics.Hunger;
using Game_World_13.Mechanics.Level_Player.Character;
using Game_World_13.Mechanics.Thirst;

namespace Game_World_13.Mechanics.Item
{
    public class ItemUseData
    {
        public int Hunger { get; set; }
        public int Thirst { get; set; }
        public int Hp { get; set; }
        public bool HpScaledByMetabolism { get; set; }
    }

    public static class ItemUse
    {
        private static readonly Dictionary<string, ItemUseData> Map = new()
        {
            ["food"] = new() { Hunger = 40, Hp = 2, HpScaledByMetabolism = true },
            ["water"] = new() { Thirst = 50 },
            ["bandage"] = new() { Hp = 2 },
            ["medkit"] = new() { Hp = 6 }
        };

        public static bool IsUsable(string id) => Map.ContainsKey(id);

        // null — использовать можно, иначе причина отказа.
        public static string? Check(PlayerCharacter c, string id)
        {
            if (!Map.TryGetValue(id, out var u)) return "Этот предмет нельзя использовать.";

            bool needFood = u.Hunger > 0 && c.Hunger < 100;
            bool needWater = u.Thirst > 0 && c.Thirst < 100;
            bool needHp = u.Hp > 0 && c.HP < c.MaxHP;

            if (!needFood && !needWater && !needHp) return "Сейчас в этом нет нужды.";
            return null;
        }

        // Применяет эффект и списывает 1 штуку. Возвращает описание результата.
        public static string Use(PlayerCharacter c, string id)
        {
            var u = Map[id];
            var parts = new List<string>();

            if (u.Hunger > 0)
            {
                int before = c.Hunger;
                HungerSystem.Restore(c, u.Hunger);
                if (c.Hunger > before) parts.Add($"сытость +{c.Hunger - before}");
            }

            if (u.Thirst > 0)
            {
                int before = c.Thirst;
                ThirstSystem.Restore(c, u.Thirst);
                if (c.Thirst > before) parts.Add($"вода +{c.Thirst - before}");
            }

            if (u.Hp > 0)
            {
                int heal = u.Hp;
                if (u.HpScaledByMetabolism)
                {
                    int percent = EffectCalculator.GetMultiplierPercent(c, EffectType.FoodHealPercent);
                    heal = Math.Max(1, (int)Math.Round(heal * percent / 100.0));
                }

                int real = HealthSystem.Heal(c, heal);
                if (real > 0) parts.Add($"HP +{real}");
            }

            c.Inventory.Remove(id, 1);
            return parts.Count > 0 ? string.Join(", ", parts) : "без эффекта";
        }
    }
}