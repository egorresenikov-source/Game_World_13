using System.Collections.Generic;
using System.Linq;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.Data
{

    // База данных рас

    public static class RaceDatabase
    {
        private static readonly List<RaceData> _races = new()
        {
            new RaceData
            {
                Race = Race.Human,
                Name = "Человек",
                Description = "Адаптивные выжившие. +10% сопротивления кошмарам.",
                SpecialAbility = "Адаптивность: +5 кг к грузоподъёмности, +10% сопротивление Царству кошмаров",
                BaseStats = new Dictionary<Characteristic, int>
                {
                    { Characteristic.STR, 5 },
                    { Characteristic.DEX, 5 },
                    { Characteristic.INT, 5 },
                    { Characteristic.TECH, 5 },
                    { Characteristic.CHA, 5 },
                    { Characteristic.WILL, 5 }
                }
            },
            new RaceData
            {
                Race = Race.Shek,
                Name = "Шек",
                Description = "Хладнокровные воины. Иммунитет к жаре, +15% урон мехов.",
                SpecialAbility = "Хладнокровие: иммунитет к жаре. (+15% урон в мехах — в разработке)",
                BaseStats = new Dictionary<Characteristic, int>
                {
                    { Characteristic.STR, 6 },
                    { Characteristic.DEX, 5 },
                    { Characteristic.INT, 4 },
                    { Characteristic.TECH, 5 },
                    { Characteristic.CHA, 4 },
                    { Characteristic.WILL, 6 }
                }
            },
            new RaceData
            {
                Race = Race.Heever,
                Name = "Хивер",
                Description = "Ульевые существа. Связь с биодронами.",
                SpecialAbility = "Ульевая связь: +20% эффективность дронов (в разработке)",
                BaseStats = new Dictionary<Characteristic, int>
                {
                    { Characteristic.STR, 4 },
                    { Characteristic.DEX, 6 },
                    { Characteristic.INT, 5 },
                    { Characteristic.TECH, 4 },
                    { Characteristic.CHA, 3 },
                    { Characteristic.WILL, 5 }
                }
            },
            new RaceData
            {
                Race = Race.Android,
                Name = "Андроид",
                Description = "Андроид или ИИ. Второй пилот меха. Может быть только андроидом или ИИ.",
                SpecialAbility = "Синергия: +1 ранг меха, авторемонт (в разработке)",
                BaseStats = new Dictionary<Characteristic, int>
                {
                    { Characteristic.STR, 5 },   
                    { Characteristic.DEX, 6 },  
                    { Characteristic.INT, 8 },
                    { Characteristic.TECH, 7 },
                    { Characteristic.CHA, 3 },   
                    { Characteristic.WILL, 5 }
                }
            }
        };

        public static RaceData GetRace(Race race)
        {
            return _races.FirstOrDefault(r => r.Race == race);
        }

        public static List<RaceData> GetAll()
        {
            return _races;
        }
    }
}