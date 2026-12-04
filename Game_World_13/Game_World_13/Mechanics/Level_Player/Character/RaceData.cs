using System.Collections.Generic;

namespace Game_World_13.Mechanics.Level_Player.Character
{
 
    // Данные расы: базовые характеристики и описание

    public class RaceData
    {
        public Race Race { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string SpecialAbility { get; set; }
        public Dictionary<Characteristic, int> BaseStats { get; set; }
    }
}