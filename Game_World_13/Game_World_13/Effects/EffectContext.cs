namespace Game_World_13.Effects
{
    // Где именно работает эффект

    public enum EffectContext
    {
        General,

        // Бой
        Melee,      // холодное оружие
        Ranged,     // огнестрел
        Evasion,    // уклонение
        Stealth,    // скрытность
        Defense,    // защита

        // Навыки
        Hacking,          // взлом
        Repair,           // ремонт
        CraftingMedicine, // крафт медикаментов
        CraftingFuel,     // крафт топлива
        Search,           // поиск ресурсов
        Hunt,             // охота
        Persuasion,       // убеждение
        Memory,           // запоминание
        Logic,            // логика
        Piloting,         // пилотирование

        // Сопротивления
        Disease,    // болезни
        Heat,       // жара
        Radiation,  // радиация
        Fear,       // страх
        Nightmare   // Царство кошмаров
    }
}