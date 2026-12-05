using System.Collections.Generic;
using System.Linq;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.Data
{
    // База данных режимов сложности

    public static class DifficultyDatabase
    {
        private static readonly List<DifficultyData> _difficulties = new()
        {
            new DifficultyData
            {
                Difficulty = Difficulty.Easy,
                Name = "Лёгкий",
                TraitPointsLimit = 15,
                Description = "Опытный выживший. Много очков на черты.",
                AtmosphericQuote = "Ты пришёл в Пустошь не с пустыми руками. За плечами — опыт, шрамы и пара историй, которые ты не расскажешь у костра. Мир всё равно попробует тебя сломать. Но сегодня — не сегодня."
            },
            new DifficultyData
            {
                Difficulty = Difficulty.Normal,
                Name = "Нормальный",
                TraitPointsLimit = 10,
                Description = "Баланс. Рекомендуемый старт.",
                AtmosphericQuote = "Ты один из многих. Не герой, не изгой. Просто тот, кто решил не умирать. Баланс между тем, что ты умеешь, и тем, что мир у тебя отнимет."
            },
            new DifficultyData
            {
                Difficulty = Difficulty.Hard,
                Name = "Сложный",
                TraitPointsLimit = 5,
                Description = "Обычный человек. Минимум преимуществ.",
                AtmosphericQuote = "У тебя почти ничего нет. Пара черт, пара рук, голова на плечах. Пустошь не обещает, что этого хватит. Но ты всё равно идёшь."
            },
            new DifficultyData
            {
                Difficulty = Difficulty.CursedFate,
                Name = "Проклятая судьба",
                TraitPointsLimit = 0,
                Description = "Только отрицательные черты. Выживание на грани.",
                AtmosphericQuote = "Боги и демоны сломали свои игральные кости... Отныне даже они не знают будущего. Царство кошмаров теперь не сдерживается... Теперь это история не про выживших, а про смерть и про то, что выжившие успели сделать перед ней.",
                IsLocked = true,
                LockMessage = "Подключение невозможно...\nДанный сервер под карантином."
            }
        };

        public static DifficultyData GetDifficulty(Difficulty difficulty)
        {
            return _difficulties.FirstOrDefault(d => d.Difficulty == difficulty);
        }

        public static List<DifficultyData> GetAll()
        {
            return _difficulties;
        }
    }
}
