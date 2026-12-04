using System.Collections.Generic;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.Effects
{
    // Расовые бонусы. Считаются в кг и процентах
    public static class RaceEffects
    {
        public static readonly Dictionary<Race, List<TraitEffect>> Map = new()
        {
            [Race.Human] = new()
            {
                new TraitEffect { Type = EffectType.CarryWeightFlat, Value = 5 },
                TraitEffect.Percent(EffectType.ResistancePercent, 10, EffectContext.Nightmare)
            },

            [Race.Shek] = new()
            {
                // Хладнокровие: иммунитет к жаре
                TraitEffect.Percent(EffectType.ResistancePercent, 100, EffectContext.Heat)
                // TODO: +15% урон в мехах — когда появятся мехи
            },

            [Race.Heever] = new()
            {
                // TODO: +20% эффективность дронов — когда появятся дроны
            },

            [Race.Android] = new()
            {
                // TODO: синергия с мехом, авторемонт — когда появятся мехи
            }
        };
    }
}