namespace Game_World_13.Effects
{
    //Тип эффекта черты

    public enum EffectType
    {
        StatFlat,           // постоянное изменение характеристики (+2 СИЛ)
        StatContext,        // характеристика только в контексте (+2 ЛОВ на уклонение)
        CheckBonus,         // бонус к проверке в пунктах (1 пункт = 5%)
        MaxHpPercent,       // изменение максимального HP, %
        ResistancePercent,  // сопротивление (болезнь, радиация, страх), %
        FatigueRatePercent, // скорость накопления усталости, % (100 = норма)
        FoodHealPercent,    // эффективность лечения едой, % (100 = норма)
        ConsumptionPercent, // расход еды/воды, % (100 = норма)
        CraftTimePercent,   // время крафта, % (100 = норма)
        LoyaltyPerDay,      // лояльность NPC в день
        Flag,               // особый эффект, обрабатывается по ключу
        CarryWeightFlat     // бонус к грузоподъёмности, кг
    }
}