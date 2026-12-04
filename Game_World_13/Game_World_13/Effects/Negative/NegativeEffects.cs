using System.Collections.Generic;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.Effects.Negative
{
    //Эффекты отрицательных черт
    public static class NegativeEffects
    {
        public static readonly Dictionary<string, List<TraitEffect>> Map = new()
        {
            // Физические
            ["fragile_health"] = new() { TraitEffect.Percent(EffectType.ResistancePercent, -10, EffectContext.Disease) },
            ["easily_tired"] = new() { TraitEffect.Percent(EffectType.FatigueRatePercent, 100) },
            ["slow_metabolism"] = new() { TraitEffect.Percent(EffectType.FoodHealPercent, -50) },
            ["weakling"] = new() { TraitEffect.Flat(Characteristic.STR, -2) },
            ["clumsy"] = new() { TraitEffect.Flat(Characteristic.DEX, -2) },

            // Ментальные
            ["forgetful"] = new() { TraitEffect.Scoped(Characteristic.INT, EffectContext.Memory, -2) },
            ["anxiety"] = new()
            {
                TraitEffect.Flat(Characteristic.WILL, -2),
                TraitEffect.Mark("fear_prone")
            },
            ["logical_blindness"] = new() { TraitEffect.Scoped(Characteristic.INT, EffectContext.Logic, -2) },
            ["bad_premonition"] = new() { TraitEffect.Mark("gm_may_reroll_success") },

            // Социальные
            ["unsociable"] = new() { TraitEffect.Flat(Characteristic.CHA, -2) },
            ["lone_wolf"] = new() { TraitEffect.Percent(EffectType.LoyaltyPerDay, -1) },
            ["unconvincing"] = new() { TraitEffect.Bonus(EffectContext.Persuasion, -2) },
            ["stuttering"] = new() { TraitEffect.Mark("auto_fail_persuasion") },

            // Технические
            ["technophobe"] = new()
            {
                TraitEffect.Flat(Characteristic.TECH, -2),
                TraitEffect.Percent(EffectType.CraftTimePercent, 20)
            },
            ["electronics_failure"] = new() { TraitEffect.Bonus(EffectContext.Hacking, -4) },
            ["clumsy_hands"] = new() { TraitEffect.Bonus(EffectContext.Repair, -4) },

            // Боевые
            ["bad_shooter"] = new() { TraitEffect.Scoped(Characteristic.TECH, EffectContext.Ranged, -2) },
            ["clumsy_fighter"] = new()
            {
                TraitEffect.Scoped(Characteristic.STR, EffectContext.Melee, -2),
                TraitEffect.Scoped(Characteristic.DEX, EffectContext.Melee, -2)
            },
            ["easily_wounded"] = new() { TraitEffect.Scoped(Characteristic.DEX, EffectContext.Defense, -2) },
            ["fragile_body"] = new() { TraitEffect.Percent(EffectType.MaxHpPercent, -10) },

            // Выживание
            ["topographic_cretinism"] = new() { TraitEffect.Bonus(EffectContext.Search, -4) },
            ["bloodthirst"] = new() { TraitEffect.Bonus(EffectContext.Hunt, -4) },
            ["gluttonous"] = new() { TraitEffect.Percent(EffectType.ConsumptionPercent, 20) },
            ["radiation_allergy"] = new() { TraitEffect.Percent(EffectType.ResistancePercent, -50, EffectContext.Radiation) }
        };
    }
}