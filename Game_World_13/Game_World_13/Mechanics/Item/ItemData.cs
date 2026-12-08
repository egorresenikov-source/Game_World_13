using System;
using System.Collections.Generic;
using System.Linq;
using Game_World_13.Mechanics.Equipment;

namespace Game_World_13.Mechanics.Item
{
    // Предмет. Используется и как прототип в базе, и как экземпляр в игре!!!
    public class ItemData
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Weight { get; set; }
        public ItemCategory Category { get; set; }
        public bool Stackable { get; set; } = true;
        public int Quantity { get; set; } = 1;

        // Габарит.
        public ItemSize Size { get; set; } = ItemSize.Small;

        // Контейнер.
        public double PocketCapacity { get; set; }
        public ItemSize MaxItemSize { get; set; } = ItemSize.Huge;
        public List<ItemCategory> AllowedCategories { get; set; } = new();
        public List<ItemData> Contents { get; set; } = new();

        public double ContentsWeight => Contents.Sum(c => c.TotalWeight);
        public double TotalWeight => Weight * Quantity + ContentsWeight;
        public double FreeSpace => Math.Max(0, PocketCapacity - ContentsWeight);

        // Мебель: нельзя поднять, только открыть.
        public bool IsFixed { get; set; }

        // Примет ли контейнер предмет (без учёта места).
        public bool Accepts(ItemData item)
        {
            if (PocketCapacity <= 0) return false;
            if (item.Size > MaxItemSize) return false;
            if (AllowedCategories.Count > 0 && !AllowedCategories.Contains(item.Category)) return false;
            return true;
        }

        // Прочность.
        public int MaxDurability { get; set; }
        public int Durability { get; set; }

        public bool HasDurability => MaxDurability > 0;
        public bool IsBroken => HasDurability && Durability <= 0;

        public void ApplyWear(int amount)
        {
            if (!HasDurability) return;
            Durability = Math.Max(0, Durability - amount);
        }

        public void Repair(int amount)
        {
            if (!HasDurability) return;
            Durability = Math.Min(MaxDurability, Durability + amount);
        }

        // Экипировка.
        public EquipmentSlot Slot { get; set; } = EquipmentSlot.None;
        public bool CanEquip => Slot != EquipmentSlot.None;

        public ItemData Clone(int quantity)
        {
            return new ItemData
            {
                Id = Id,
                Name = Name,
                Description = Description,
                Weight = Weight,
                Category = Category,
                Stackable = Stackable,
                Slot = Slot,
                Size = Size,
                MaxDurability = MaxDurability,
                Durability = Durability,
                PocketCapacity = PocketCapacity,
                MaxItemSize = MaxItemSize,
                AllowedCategories = new List<ItemCategory>(AllowedCategories),
                Quantity = quantity,
                IsFixed = IsFixed,
                Contents = Contents.Select(c => c.Clone(c.Quantity)).ToList()
            };
        }
    }
}