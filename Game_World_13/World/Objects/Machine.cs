namespace Game_World_13.World.Objects
{
    public enum MachineKind { Generator, Airlock, Light, WaterPlant, Heating, AirFilter }

    // Установка в зоне бункера. Название и максимумы берутся из базы локаций,
    // в сохранение уходит только состояние.
    public class Machine
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public MachineKind Kind { get; set; }

        public int MaxDurability { get; set; }
        public int Durability { get; set; }

        // Только для генератора.
        public bool IsRunning { get; set; }
        public double Fuel { get; set; }
        public double FuelCapacity { get; set; }

        public bool IsIntact => Durability > 0;

        public void ApplyWear(int amount) => Durability = Math.Max(0, Durability - amount);
        public void Repair(int amount) => Durability = Math.Min(MaxDurability, Durability + amount);
    }
}
