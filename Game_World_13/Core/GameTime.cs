using System;
using Game_World_13.Effects;
using Game_World_13.Mechanics.HP;
using Game_World_13.Mechanics.Hunger;
using Game_World_13.Mechanics.Level_Player.Character;
using Game_World_13.Mechanics.Thirst;
using Game_World_13.World.Objects;

namespace Game_World_13.Core
{
    // Ход времени в минутах. Часовые эффекты срабатывают на границе часа.
    public static class GameTime
    {
        public const int MinutesPerHour = 60;
        public const int FatiguePerHour = 4;

        private const int HoursPerStarvationDamage = 4;
        private const int HoursPerDehydrationDamage = 2;

        // Продвинуть время на минуты.
        public static void Advance(PlayerCharacter c, int minutes, bool sleeping = false)
        {
            if (minutes <= 0) return;

            int remaining = minutes;

            while (remaining > 0)
            {
                // Шагаем до ближайшей границы часа, не дальше
                int toHour = MinutesPerHour - (c.TotalMinutes % MinutesPerHour);
                int step = Math.Min(remaining, toHour);

                c.TotalMinutes += step;
                remaining -= step;

                if (c.TotalMinutes % MinutesPerHour == 0)
                    TickHour(c, sleeping);

                if (HealthSystem.IsDead(c)) break;
            }

            if (sleeping && !HealthSystem.IsDead(c)) c.Fatigue = 0;
        }

        public static void AdvanceHours(PlayerCharacter c, int hours, bool sleeping = false)
            => Advance(c, hours * MinutesPerHour, sleeping);

        // Сон. Принимает минуты.
        public static void Sleep(PlayerCharacter c, int minutes) => Advance(c, minutes, sleeping: true);

        // Один полный час жизни.
        private static void TickHour(PlayerCharacter c, bool sleeping)
        {
            HungerSystem.Advance(c, 1);
            ThirstSystem.Advance(c, 1);

            if (c.CurrentLocation != null)
                BunkerSystem.TickHour(c.CurrentLocation);

            if (!sleeping)
            {
                int percent = EffectCalculator.GetMultiplierPercent(c, EffectType.FatigueRatePercent);
                int gain = Math.Max(1, (int)Math.Round(FatiguePerHour * percent / 100.0));
                c.Fatigue = Math.Min(100, c.Fatigue + gain);
            }

            if (HungerSystem.IsStarving(c))
            {
                c.HoursWithoutFood++;
                if (c.HoursWithoutFood >= HoursPerStarvationDamage)
                {
                    c.HoursWithoutFood -= HoursPerStarvationDamage;
                    HealthSystem.Damage(c, 1);
                }
            }

            if (ThirstSystem.IsDehydrated(c))
            {
                c.HoursWithoutWater++;
                if (c.HoursWithoutWater >= HoursPerDehydrationDamage)
                {
                    c.HoursWithoutWater -= HoursPerDehydrationDamage;
                    HealthSystem.Damage(c, 1);
                }
            }
        }

        // Строка времени для шапки.
        public static string Clock(PlayerCharacter c) => $"День {c.Day}, {c.Hour:00}:{c.Minute:00}";
    }
}