using System.Collections.Generic;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.Effects.Positive
{
    //Эффекты положительных черт: Id черты → список эффектов
    public static class PositiveEffects
    {
        public static readonly Dictionary<string, List<TraitEffect>> Map = new()
        {
            // Физические
            ["strong_health"] = new() { TraitEffect.Percent(EffectType.ResistancePercent, 10, EffectContext.Disease) },
            ["enduring"] = new() { TraitEffect.Percent(EffectType.FatigueRatePercent, -50) },
            ["fast_metabolism"] = new() { TraitEffect.Percent(EffectType.FoodHealPercent, 50) },
            ["strongman"] = new() { TraitEffect.Flat(Characteristic.STR, 2) },
            ["acrobat"] = new()
            {
                TraitEffect.Scoped(Characteristic.DEX, EffectContext.Evasion, 2),
                TraitEffect.Scoped(Characteristic.DEX, EffectContext.Stealth, 2)
            },

            // Ментальные
            ["phenomenal_memory"] = new() { TraitEffect.Scoped(Characteristic.INT, EffectContext.Memory, 2) },
            ["cold_mind"] = new()
            {
                TraitEffect.Flat(Characteristic.WILL, 2),
                TraitEffect.Mark("light_fear_immunity")
            },
            ["analyst"] = new()
            {
                TraitEffect.Scoped(Characteristic.INT, EffectContext.Logic, 2),
                TraitEffect.Scoped(Characteristic.INT, EffectContext.Hacking, 2)
            },
            ["intuition"] = new() { TraitEffect.Mark("reroll_once_per_day") },

            // Социальные
            ["charisma"] = new() { TraitEffect.Flat(Characteristic.CHA, 2) },
            ["born_leader"] = new() { TraitEffect.Percent(EffectType.LoyaltyPerDay, 1) },
            ["convincing"] = new() { TraitEffect.Bonus(EffectContext.Persuasion, 2) },
            ["gift_of_persuasion"] = new() { TraitEffect.Mark("auto_success_persuasion") },

            // Технические
            ["born_tech"] = new()
            {
                TraitEffect.Flat(Characteristic.TECH, 2),
                TraitEffect.Percent(EffectType.CraftTimePercent, -20)
            },
            ["electronic"] = new() { TraitEffect.Bonus(EffectContext.Hacking, 4) },
            ["mechanic"] = new() { TraitEffect.Bonus(EffectContext.Repair, 4) },
            ["chemist"] = new()
            {
                TraitEffect.Bonus(EffectContext.CraftingMedicine, 4),
                TraitEffect.Bonus(EffectContext.CraftingFuel, 4)
            },

            // Боевые
            ["sharpshooter"] = new() { TraitEffect.Scoped(Characteristic.TECH, EffectContext.Ranged, 2) },
            ["melee_master"] = new()
            {
                TraitEffect.Scoped(Characteristic.STR, EffectContext.Melee, 2),
                TraitEffect.Scoped(Characteristic.DEX, EffectContext.Melee, 2)
            },
            ["evasion"] = new() { TraitEffect.Scoped(Characteristic.DEX, EffectContext.Defense, 2) },
            ["resilience"] = new() { TraitEffect.Percent(EffectType.MaxHpPercent, 10) },

            // Выживание
            ["tracker"] = new() { TraitEffect.Bonus(EffectContext.Search, 4) },
            ["hunter"] = new() { TraitEffect.Bonus(EffectContext.Hunt, 4) },
            ["survivalist"] = new() { TraitEffect.Percent(EffectType.ConsumptionPercent, -20) },
            ["radiation_adaptation"] = new() { TraitEffect.Percent(EffectType.ResistancePercent, 50, EffectContext.Radiation) }
        };
    }
}