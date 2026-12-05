using System;
using Game_World_13.Effects;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.Mechanics.Hunger
{
    public static class HungerSystem
    {
        public const int BaseLossPerHour = 4;

        // Расход с учётом черт (Выживальщик, Прожорливый)
        public static int LossPerHour(PlayerCharacter c)
        {
            int percent = EffectCalculator.GetMultiplierPercent(c, EffectType.ConsumptionPercent);
            return Math.Max(1, (int)Math.Round(BaseLossPerHour * percent / 100.0));
        }

        public static void Advance(PlayerCharacter c, int hours)
        {
            c.Hunger = Math.Max(0, c.Hunger - LossPerHour(c) * hours);
        }

        public static void Restore(PlayerCharacter c, int amount)
        {
            c.Hunger = Math.Min(100, c.Hunger + amount);
            c.HoursWithoutFood = 0;
        }

        public static bool IsStarving(PlayerCharacter c) => c.Hunger <= 0;
    }
}