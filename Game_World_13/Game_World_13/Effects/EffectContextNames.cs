namespace Game_World_13.Effects
{
    // Русские названия контекстов эффектов
    public static class EffectContextNames
    {
        public static string GetName(EffectContext ctx) => ctx switch
        {
            // Общие
            EffectContext.General => "Общее",

            // Бой
            EffectContext.Melee => "Ближний бой",
            EffectContext.Ranged => "Дальний бой",
            EffectContext.Evasion => "Уклонение",
            EffectContext.Stealth => "Скрытность",
            EffectContext.Defense => "Защита",

            // Навыки
            EffectContext.Hacking => "Взлом",
            EffectContext.Repair => "Ремонт",
            EffectContext.CraftingMedicine => "Крафт медикаментов",
            EffectContext.CraftingFuel => "Крафт топлива",
            EffectContext.Search => "Поиск ресурсов",
            EffectContext.Hunt => "Охота",
            EffectContext.Persuasion => "Убеждение",
            EffectContext.Memory => "Запоминание",
            EffectContext.Logic => "Логика",
            EffectContext.Piloting => "Пилотирование",

            // Сопротивления
            EffectContext.Disease => "Болезни",
            EffectContext.Heat => "Жара",
            EffectContext.Radiation => "Радиация",
            EffectContext.Fear => "Страх",
            EffectContext.Nightmare => "Царство кошмаров",

            _ => ctx.ToString()
        };
    }
}