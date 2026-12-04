using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.Effects
{
    //Один эффект черты. Черта может давать несколько эффектов.
    public class TraitEffect
    {
        public EffectType Type { get; set; }
        public Characteristic Stat { get; set; }
        public EffectContext Context { get; set; } = EffectContext.General;
        public int Value { get; set; }
        public string Key { get; set; }   // только для Flag

        // Короткие фабрики
        public static TraitEffect Flat(Characteristic stat, int value)
            => new() { Type = EffectType.StatFlat, Stat = stat, Value = value };

        public static TraitEffect Scoped(Characteristic stat, EffectContext ctx, int value)
            => new() { Type = EffectType.StatContext, Stat = stat, Context = ctx, Value = value };

        public static TraitEffect Bonus(EffectContext ctx, int value)
            => new() { Type = EffectType.CheckBonus, Context = ctx, Value = value };

        public static TraitEffect Percent(EffectType type, int value, EffectContext ctx = EffectContext.General)
            => new() { Type = type, Context = ctx, Value = value };

        public static TraitEffect Mark(string key)
            => new() { Type = EffectType.Flag, Key = key };
    }
}