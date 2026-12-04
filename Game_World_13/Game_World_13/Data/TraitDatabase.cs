using System.Collections.Generic;
using System.Linq;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.Data
{

    // База данных черт

    public static class TraitDatabase
    {
        private static readonly List<Trait> _traits = new()
        {
            // === ПОЛОЖИТЕЛЬНЫЕ ЧЕРТЫ ===
            // Физические
            new Trait { Id = "strong_health", Name = "Крепкое здоровье", Type = TraitType.Positive, Cost = 3, Category = "Physical", Description = "+10% сопротивления болезням" },
            new Trait { Id = "enduring", Name = "Выносливый", Type = TraitType.Positive, Cost = 2, Category = "Physical", Description = "Усталость x2 медленнее" },
            new Trait { Id = "fast_metabolism", Name = "Быстрый метаболизм", Type = TraitType.Positive, Cost = 2, Category = "Physical", Description = "Еда восстанавливает +50% HP" },
            new Trait { Id = "strongman", Name = "Силач", Type = TraitType.Positive, Cost = 4, Category = "Physical", Description = "+2 СИЛ" },
            new Trait { Id = "acrobat", Name = "Акробат", Type = TraitType.Positive, Cost = 3, Category = "Physical", Description = "+2 ЛОВ (уклонение, скрытность)" },

            // Ментальные
            new Trait { Id = "phenomenal_memory", Name = "Феноменальная память", Type = TraitType.Positive, Cost = 2, Category = "Mental", Description = "+2 ИНТ (запоминание)" },
            new Trait { Id = "cold_mind", Name = "Холодный рассудок", Type = TraitType.Positive, Cost = 4, Category = "Mental", Description = "+2 ВОЛ, иммунитет к лёгкому страху" },
            new Trait { Id = "analyst", Name = "Аналитик", Type = TraitType.Positive, Cost = 3, Category = "Mental", Description = "+2 ИНТ (логика, взлом)" },
            new Trait { Id = "intuition", Name = "Интуиция", Type = TraitType.Positive, Cost = 2, Category = "Mental", Description = "1 раз/день переброс (не крит)" },

            // Социальные
            new Trait { Id = "charisma", Name = "Харизма", Type = TraitType.Positive, Cost = 3, Category = "Social", Description = "+2 ХАР" },
            new Trait { Id = "born_leader", Name = "Прирождённый лидер", Type = TraitType.Positive, Cost = 4, Category = "Social", Description = "NPC лояльность +1/день" },
            new Trait { Id = "convincing", Name = "Убедительный", Type = TraitType.Positive, Cost = 2, Category = "Social", Description = "+2 к убеждению" },
            new Trait { Id = "gift_of_persuasion", Name = "Дар убеждения", Type = TraitType.Positive, Cost = 3, Category = "Social", Description = "1 раз/день автоуспех ХАР (DC≤15)" },

            // Технические
            new Trait { Id = "born_tech", Name = "Прирождённый технарь", Type = TraitType.Positive, Cost = 4, Category = "Technical", Description = "+2 ТЕХ, время крафта –20%" },
            new Trait { Id = "electronic", Name = "Электроник", Type = TraitType.Positive, Cost = 3, Category = "Technical", Description = "+4 к взлому" },
            new Trait { Id = "mechanic", Name = "Механик", Type = TraitType.Positive, Cost = 3, Category = "Technical", Description = "+4 к ремонту" },
            new Trait { Id = "chemist", Name = "Химик", Type = TraitType.Positive, Cost = 2, Category = "Technical", Description = "+4 к крафту медикаментов/топлива" },

            // Боевые
            new Trait { Id = "sharpshooter", Name = "Меткий стрелок", Type = TraitType.Positive, Cost = 3, Category = "Combat", Description = "+2 ТЕХ (огнестрел)" },
            new Trait { Id = "melee_master", Name = "Мастер ближнего боя", Type = TraitType.Positive, Cost = 3, Category = "Combat", Description = "+2 СИЛ/ЛОВ (холодное)" },
            new Trait { Id = "evasion", Name = "Уклонение", Type = TraitType.Positive, Cost = 4, Category = "Combat", Description = "+2 ЛОВ (защита)" },
            new Trait { Id = "resilience", Name = "Стойкость", Type = TraitType.Positive, Cost = 3, Category = "Combat", Description = "+10% HP" },

            // Выживание
            new Trait { Id = "tracker", Name = "Следопыт", Type = TraitType.Positive, Cost = 3, Category = "Survival", Description = "+4 к поиску ресурсов" },
            new Trait { Id = "hunter", Name = "Охотник", Type = TraitType.Positive, Cost = 2, Category = "Survival", Description = "+4 к охоте" },
            new Trait { Id = "survivalist", Name = "Выживальщик", Type = TraitType.Positive, Cost = 3, Category = "Survival", Description = "Расход воды/еды –20%" },
            new Trait { Id = "radiation_adaptation", Name = "Адаптация к радиации", Type = TraitType.Positive, Cost = 4, Category = "Survival", Description = "Сопротивление +50%" },

            // === ОТРИЦАТЕЛЬНЫЕ ЧЕРТЫ ===
            // Физические
            new Trait { Id = "fragile_health", Name = "Хрупкое здоровье", Type = TraitType.Negative, Cost = 3, Category = "Physical", Description = "–10% сопротивления" },
            new Trait { Id = "easily_tired", Name = "Легко устаю", Type = TraitType.Negative, Cost = 2, Category = "Physical", Description = "Усталость x2 быстрее" },
            new Trait { Id = "slow_metabolism", Name = "Медленный метаболизм", Type = TraitType.Negative, Cost = 2, Category = "Physical", Description = "Еда восстанавливает –50%" },
            new Trait { Id = "weakling", Name = "Слабак", Type = TraitType.Negative, Cost = 4, Category = "Physical", Description = "–2 СИЛ" },
            new Trait { Id = "clumsy", Name = "Неуклюжий", Type = TraitType.Negative, Cost = 3, Category = "Physical", Description = "–2 ЛОВ" },

            // Ментальные
            new Trait { Id = "forgetful", Name = "Забывчивый", Type = TraitType.Negative, Cost = 2, Category = "Mental", Description = "–2 ИНТ (запоминание)" },
            new Trait { Id = "anxiety", Name = "Тревожность", Type = TraitType.Negative, Cost = 4, Category = "Mental", Description = "–2 ВОЛ, подвержен страху" },
            new Trait { Id = "logical_blindness", Name = "Логическая слепота", Type = TraitType.Negative, Cost = 3, Category = "Mental", Description = "–2 ИНТ (логика)" },
            new Trait { Id = "bad_premonition", Name = "Плохое предчувствие", Type = TraitType.Negative, Cost = 2, Category = "Mental", Description = "1 раз/день мастер может перебросить успех" },

            // Социальные
            new Trait { Id = "unsociable", Name = "Нелюдим", Type = TraitType.Negative, Cost = 3, Category = "Social", Description = "–2 ХАР" },
            new Trait { Id = "lone_wolf", Name = "Одинокий волк", Type = TraitType.Negative, Cost = 4, Category = "Social", Description = "NPC лояльность –1/день" },
            new Trait { Id = "unconvincing", Name = "Неубедительный", Type = TraitType.Negative, Cost = 2, Category = "Social", Description = "–2 к убеждению" },
            new Trait { Id = "stuttering", Name = "Заикание", Type = TraitType.Negative, Cost = 3, Category = "Social", Description = "1 раз/день автопровал ХАР" },

            // Технические
            new Trait { Id = "technophobe", Name = "Технофоб", Type = TraitType.Negative, Cost = 4, Category = "Technical", Description = "–2 ТЕХ, время крафта +20%" },
            new Trait { Id = "electronics_failure", Name = "Неудачник с электроникой", Type = TraitType.Negative, Cost = 3, Category = "Technical", Description = "–4 к взлому" },
            new Trait { Id = "clumsy_hands", Name = "Руки-крюки", Type = TraitType.Negative, Cost = 3, Category = "Technical", Description = "–4 к ремонту" },

            // Боевые
            new Trait { Id = "bad_shooter", Name = "Плохой стрелок", Type = TraitType.Negative, Cost = 3, Category = "Combat", Description = "–2 ТЕХ (огнестрел)" },
            new Trait { Id = "clumsy_fighter", Name = "Неуклюжий боец", Type = TraitType.Negative, Cost = 3, Category = "Combat", Description = "–2 СИЛ/ЛОВ (холодное)" },
            new Trait { Id = "easily_wounded", Name = "Легко ранимый", Type = TraitType.Negative, Cost = 4, Category = "Combat", Description = "–2 ЛОВ (защита)" },
            new Trait { Id = "fragile_body", Name = "Хрупкое телосложение", Type = TraitType.Negative, Cost = 3, Category = "Combat", Description = "–10% HP" },

            // Выживание
            new Trait { Id = "topographic_cretinism", Name = "Топографический кретинизм", Type = TraitType.Negative, Cost = 3, Category = "Survival", Description = "–4 к поиску ресурсов" },
            new Trait { Id = "bloodthirst", Name = "Жажда крови", Type = TraitType.Negative, Cost = 2, Category = "Survival", Description = "–4 к охоте" },
            new Trait { Id = "gluttonous", Name = "Прожорливый", Type = TraitType.Negative, Cost = 3, Category = "Survival", Description = "Расход воды/еды +20%" },
            new Trait { Id = "radiation_allergy", Name = "Аллергия на радиацию", Type = TraitType.Negative, Cost = 4, Category = "Survival", Description = "Сопротивление –50%" }
        };

        public static List<Trait> GetPositiveTraits()
        {
            return _traits.Where(t => t.Type == TraitType.Positive).ToList();
        }

        public static List<Trait> GetNegativeTraits()
        {
            return _traits.Where(t => t.Type == TraitType.Negative).ToList();
        }

        public static Trait GetTrait(string id)
        {
            return _traits.FirstOrDefault(t => t.Id == id);
        }
    }
}
