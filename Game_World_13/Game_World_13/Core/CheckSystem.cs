using System;
using Game_World_13.Effects;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.Core
{
    // Проверки: характеристики + бонусы черт → процентный шанс
    public static class CheckSystem
    {
        // Шанс успеха в процентах (5..95)
        public static int Chance(PlayerCharacter c, Characteristic stat, EffectContext ctx, int difficulty, int skill = 0)
        {
            int score = EffectCalculator.GetStat(c, stat, ctx)
                      + skill
                      + EffectCalculator.GetCheckBonus(c, ctx)
                      - difficulty
                      + 10;

            return Math.Clamp(score * 5, 5, 95);
        }

        // Бросить проверку
        public static bool Try(PlayerCharacter c, Characteristic stat, EffectContext ctx, int difficulty, int skill = 0)
            => GameRandom.Chance(Chance(c, stat, ctx, difficulty, skill));

        // Описание проверки для вывода на экран
        public static string Describe(PlayerCharacter c, Characteristic stat, EffectContext ctx, int difficulty, int skill = 0)
        {
            int chance = Chance(c, stat, ctx, difficulty, skill);
            return $"Проверка: {EffectContextNames.GetName(ctx)} (сложность {difficulty}) — шанс {chance}%";
        }
    }
}