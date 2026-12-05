using System;
using System.Collections.Generic;
using Game_World_13.Effects.Positive;
using Game_World_13.Effects.Negative;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.Effects
{
    // Считает итоговые значения персонажа с учётом черт
    public static class EffectCalculator
    {
        public const int BaseMaxHp = 20;
        public const int MinStat = 0;
        public const int MaxStat = 10;

        // Собрать все эффекты: раса + черты
        public static List<TraitEffect> Collect(PlayerCharacter c)
        {
            var result = new List<TraitEffect>();

            if (RaceEffects.Map.TryGetValue(c.Race, out var racial))
                result.AddRange(racial);

            foreach (var t in c.PositiveTraits)
                if (PositiveEffects.Map.TryGetValue(t.Id, out var pos))
                    result.AddRange(pos);

            foreach (var t in c.NegativeTraits)
                if (NegativeEffects.Map.TryGetValue(t.Id, out var neg))
                    result.AddRange(neg);

            return result;
        }

        // Настройки грузоподъёмности
        private const double KgPerStrength = 5.0;   // кг за 1 единицу СИЛ
        private const double CarryCapBase = 45.0;   // потолок без техники

        // Грузоподъёмность: СИЛ × 5 кг + бонусы, но не выше потолка
        public static double GetCarryWeight(PlayerCharacter c)
        {
            double weight = GetStat(c, Characteristic.STR) * KgPerStrength;

            foreach (var e in Collect(c))
                if (e.Type == EffectType.CarryWeightFlat)
                    weight += e.Value;

            // TODO: силовая броня (+50%) и экзоскелет (+100%) поднимают потолок
            double cap = CarryCapBase;

            return Math.Clamp(weight, 0, cap);
        }

        // Характеристика без контекста (база + постоянные черты)
        public static int GetStat(PlayerCharacter c, Characteristic stat)
            => GetStat(c, stat, EffectContext.General);

        // Характеристика в конкретном контексте
        public static int GetStat(PlayerCharacter c, Characteristic stat, EffectContext ctx)
        {
            int value = c.Stats.TryGetValue(stat, out var v) ? v : 0;

            foreach (var e in Collect(c))
            {
                if (e.Type == EffectType.StatFlat && e.Stat == stat)
                    value += e.Value;
                else if (e.Type == EffectType.StatContext && e.Stat == stat && e.Context == ctx)
                    value += e.Value;
            }

            value -= ConditionPenalty(c, stat);            
            return Clamp(value, MinStat, MaxStat);
        }

        // Штрафы от голода, жажды и усталости.
        private static int ConditionPenalty(PlayerCharacter c, Characteristic stat)
        {
            int penalty = 0;

            if (c.Hunger <= 0 && (stat == Characteristic.STR || stat == Characteristic.DEX))
                penalty += 1;

            if (c.Thirst <= 0 && (stat == Characteristic.TECH || stat == Characteristic.WILL))
                penalty += 1;

            if (c.Fatigue >= 100)
                penalty += 2;

            return penalty;
        }

        // Бонус к проверке в пунктах (1 пункт = 5%)
        public static int GetCheckBonus(PlayerCharacter c, EffectContext ctx)
        {
            int sum = 0;
            foreach (var e in Collect(c))
                if (e.Type == EffectType.CheckBonus && e.Context == ctx)
                    sum += e.Value;
            return sum;
        }

        // Сумма процентов (сопротивления, HP, лояльность)
        public static int GetPercent(PlayerCharacter c, EffectType type, EffectContext ctx = EffectContext.General)
        {
            int sum = 0;
            foreach (var e in Collect(c))
                if (e.Type == type && e.Context == ctx)
                    sum += e.Value;
            return sum;
        }

        // Множитель: 100 = норма. Минимум 10, чтобы не обнулить механику.
        public static int GetMultiplierPercent(PlayerCharacter c, EffectType type)
            => Math.Max(10, 100 + GetPercent(c, type));

        // Максимальный HP с учётом черт
        public static int GetMaxHp(PlayerCharacter c)
        {
            int percent = 100 + GetPercent(c, EffectType.MaxHpPercent);
            return Math.Max(1, BaseMaxHp * percent / 100);
        }

        // Есть ли особый эффект
        public static bool HasFlag(PlayerCharacter c, string key)
        {
            foreach (var e in Collect(c))
                if (e.Type == EffectType.Flag && e.Key == key)
                    return true;
            return false;
        }

        private static int Clamp(int value, int min, int max)
            => value < min ? min : (value > max ? max : value);
    }
}