using System;
using System.Collections.Generic;
using Game_World_13.Core;
using Game_World_13.Data;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.World.Locations
{
    // Стартовая настройка: локация по сложности + креды.
    public static class GameStart
    {
        private const int CreditsPerPoint = 5;
        private const int CreditsCap = 50;

        // Пулы. Пополняются по мере реализации локаций.
        private static readonly Dictionary<Difficulty, string[]> Pools = new()
        {
            [Difficulty.Easy] = new[] { "delta_working" },
            [Difficulty.Normal] = new[] { "delta_damaged" },
            [Difficulty.Hard] = new[] { "delta_looted" },
            [Difficulty.CursedFate] = new[] { "delta_looted" }   
        };

        public static void Setup(PlayerCharacter c)
        {
            string locationId = GameRandom.Pick(Pools[c.Difficulty]);

            c.CurrentLocation = LocationDatabase.Create(locationId);
            c.CurrentZoneId = c.CurrentLocation.Zones[0].Id;
            c.TotalHours = 8;   // 08:00 первого дня

            int limit = DifficultyDatabase.GetDifficulty(c.Difficulty).TraitPointsLimit;
            int free = Math.Max(0, limit - c.CalculateTraitPoints());
            c.Earn(Math.Min(CreditsCap, free * CreditsPerPoint));
        }
    }
}