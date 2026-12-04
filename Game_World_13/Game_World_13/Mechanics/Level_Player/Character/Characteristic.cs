using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game_World_13.Mechanics.Level_Player.Character
{
    // Шесть основных характеристик персонажа (0-10)

    public enum Characteristic
    {
        STR,   // Сила — ближний бой, грузоподъёмность
        DEX,   // Ловкость — инициатива, уклонение, скрытность
        INT,   // Интеллект — логика, взлом, исследования
        TECH,  // Технологии — крафт, ремонт, пилотирование
        CHA,   // Харизма — убеждение, торговля, лидерство
        WILL   // Воля — сопротивление страху, психическая устойчивость
    }
}
