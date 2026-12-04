using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game_World_13.Mechanics.Level_Player.Character
{

    // Черта персонажа (положительная или отрицательная)

    public class Trait
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public TraitType Type { get; set; }
        public int Cost { get; set; }
        public string Category { get; set; }  // Physical, Mental, Social, Technical, Combat, Survival
    }
}