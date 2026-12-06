using System.Collections.Generic;
using System.Linq;

namespace Game_World_13.World.Locations
{
    public class Location
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Показывать ли время. У GameHub — нет.
        public bool ShowTime { get; set; } = true;

        // Скрытая локация, не попадает в обычные пулы.
        public bool IsSecret { get; set; }

        public List<Zone> Zones { get; set; } = new();

        public Zone? FindZone(string id) => Zones.FirstOrDefault(z => z.Id == id);
    }
}