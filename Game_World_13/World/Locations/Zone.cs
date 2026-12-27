using System.Collections.Generic;
using Game_World_13.Mechanics.Item;
using Game_World_13.World.Objects;

namespace Game_World_13.World.Locations
{
    // Часть локации: комната, секция, участок.
    public class Zone
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Можно ли здесь спать.
        public bool IsSafe { get; set; }

        // Что здесь лежит. Забирается игроком, остаток остаётся.
        public List<ItemData> Contents { get; set; } = new();

        // Установки. Стоят на месте, в инвентарь не берутся.
        public List<Machine> Machines { get; set; } = new();
    }
}