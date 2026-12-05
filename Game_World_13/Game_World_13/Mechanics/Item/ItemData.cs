namespace Game_World_13.Mechanics.Item
{
    // Предмет. Используется и как прототип в базе, и как экземпляр в инвентаре!!!
    public class ItemData
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Weight { get; set; }          // кг за 1 штуку
        public ItemCategory Category { get; set; }
        public bool Stackable { get; set; } = true;
        public int Quantity { get; set; } = 1;

        // Вес всей пачки.
        public double TotalWeight => Weight * Quantity;
    }
}