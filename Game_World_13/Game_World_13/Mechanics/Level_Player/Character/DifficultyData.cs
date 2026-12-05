using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game_World_13.Mechanics.Level_Player.Character
{
    // Данные режима сложности

    public class DifficultyData
    {
        public Difficulty Difficulty { get; set; }
        public string Name { get; set; }
        public int TraitPointsLimit { get; set; }
        public string Description { get; set; }
        public string AtmosphericQuote { get; set; }
        public bool IsLocked { get; set; }
        public string LockMessage { get; set; } = string.Empty;
    }
}