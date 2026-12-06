using System;
using Game_World_13.Effects;
using Game_World_13.Mechanics.HP;
using Game_World_13.Mechanics.Hunger;
using Game_World_13.Mechanics.Level_Player.Character;
using Game_World_13.Mechanics.Thirst;

namespace Game_World_13.Core
{
    // Ход времени. Пока вызывается вручную, позже — от действий в мире.
    public static class GameTime
    {
        public const int FatiguePerHour = 4;
        private const int HoursPerStarvationDamage = 4;
        private const int HoursPerDehydrationDamage = 2;

        public static void Advance(PlayerCharacter c, int hours, bool sleeping = false)
        {
            for (int i = 0; i < hours; i++)
            {
                c.TotalHours++;

                HungerSystem.Advance(c, 1);
                ThirstSystem.Advance(c, 1);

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

                if (HealthSystem.IsDead(c)) break;
            }

            if (sleeping) c.Fatigue = 0;
        }

        public static void Sleep(PlayerCharacter c, int hours) => Advance(c, hours, sleeping: true);
    }
}