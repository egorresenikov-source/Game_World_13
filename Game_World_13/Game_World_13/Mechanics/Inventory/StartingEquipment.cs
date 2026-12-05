using System;
using System.Collections.Generic;
using Game_World_13.Data;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.Mechanics.Inventory
{
    // Стартовые наборы по сложности + обмен очков на креды.
    public static class StartingEquipment
    {
        private const int CreditsPerPoint = 5;
        private const int CreditsCap = 50;

        private static readonly Dictionary<Difficulty, (string Id, int Count)[]> Kits = new()
        {
            [Difficulty.Easy] = new[]
            {
                ("cotton_jacket", 1), ("cotton_trousers", 1), ("sneakers", 1), ("socks", 1),
                ("vest", 1), ("pistol", 1), ("ammo", 20),
                ("medkit", 2), ("food", 5), ("water", 5)
            },
            [Difficulty.Normal] = new[]
            {
                ("cotton_jacket", 1), ("cotton_trousers", 1), ("sneakers", 1), ("socks", 1),
                ("knife", 1), ("pistol", 1), ("ammo", 10),
                ("medkit", 1), ("food", 3), ("water", 3)
            },
            [Difficulty.Hard] = new[]
            {
                ("rags", 1), ("rock", 1), ("bandage", 3), ("food", 1), ("water", 1)
            },
            [Difficulty.CursedFate] = new[]
            {
                ("tatters", 1), ("bandage", 1)
            }
        };

        public static void Give(PlayerCharacter c)
        {
            // Выдаю без проверки веса: набор обязан выдаться целиком.
            foreach (var (id, count) in Kits[c.Difficulty])
                c.Give(id, count);

            // Оставшиеся очки → креды, автоматически.
            int limit = DifficultyDatabase.GetDifficulty(c.Difficulty).TraitPointsLimit;
            int free = Math.Max(0, limit - c.CalculateTraitPoints());
            c.Earn(Math.Min(CreditsCap, free * CreditsPerPoint));
        }
    }
}
