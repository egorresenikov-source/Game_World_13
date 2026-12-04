using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game_World_13.Mechanics.Level_Player.Character
{
    // Режимы сложности. Число = лимит очков черт.

    public enum Difficulty
    {
        Easy = 15,           // Лёгкий
        Normal = 10,         // Нормальный
        Hard = 5,            // Сложный
        CursedFate = 0       // Проклятая судьба
    }
}
