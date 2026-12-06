using System;
using Game_World_13.Mechanics.Equipment;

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

        // Прочность.

        // Максимальная прочность. 0 = прочность не применяется.
        public int MaxDurability { get; set; }

        // Текущая прочность.
        public int Durability { get; set; }

        public bool HasDurability => MaxDurability > 0;
        public bool IsBroken => HasDurability && Durability <= 0;

        // Износ. Вызывается источниками износа.
        public void ApplyWear(int amount)
        {
            if (!HasDurability) return;
            Durability = Math.Max(0, Durability - amount);
        }

        // Ремонт/заплатка.
        public void Repair(int amount)
        {
            if (!HasDurability) return;
            Durability = Math.Min(MaxDurability, Durability + amount);
        }

        // Слот экипировки (куда можно надеть). None = не экипируется.
        public EquipmentSlot Slot { get; set; } = EquipmentSlot.None;

        // Можно ли экипировать
        public bool CanEquip => Slot != EquipmentSlot.None;
    }
}