using System;
using Game_World_13.Effects;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.Mechanics.Thirst
{
    public static class ThirstSystem
    {
        public const int BaseLossPerHour = 8;

        public static int LossPerHour(PlayerCharacter c)
        {
            int percent = EffectCalculator.GetMultiplierPercent(c, EffectType.ConsumptionPercent);
            return Math.Max(1, (int)Math.Round(BaseLossPerHour * percent / 100.0));
        }

        public static void Advance(PlayerCharacter c, int hours)
        {
            c.Thirst = Math.Max(0, c.Thirst - LossPerHour(c) * hours);
        }

        public static void Restore(PlayerCharacter c, int amount)
        {
            c.Thirst = Math.Min(100, c.Thirst + amount);
            c.HoursWithoutWater = 0;
        }

        public static bool IsDehydrated(PlayerCharacter c) => c.Thirst <= 0;
    }
}