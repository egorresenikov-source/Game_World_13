using System.Collections.Generic;
using Game_World_13.Mechanics.Item;

namespace Game_World_13.Mechanics.Equipment
{
    // Что надето на персонажа.
    public class EquipmentSet
    {
        private readonly Dictionary<EquipmentSlot, ItemData> _slots = new();

        public ItemData? Get(EquipmentSlot slot)
            => _slots.TryGetValue(slot, out var item) ? item : null;

        public bool IsOccupied(EquipmentSlot slot) => _slots.ContainsKey(slot);

        // Надеть предмет. Возвращает то, что было надето раньше (или null).
        public ItemData? Equip(EquipmentSlot slot, ItemData item)
        {
            _slots.TryGetValue(slot, out var previous);
            _slots[slot] = item;
            return previous;
        }

        // Снять предмет. Возвращает снятое (или null, если слот пуст).
        public ItemData? Unequip(EquipmentSlot slot)
        {
            if (_slots.TryGetValue(slot, out var item))
            {
                _slots.Remove(slot);
                return item;
            }
            return null;
        }

        // Все занятые слоты.
        public IEnumerable<(EquipmentSlot Slot, ItemData Item)> GetAll()
        {
            foreach (var kvp in _slots)
                yield return (kvp.Key, kvp.Value);
        }

        // Общий вес надетого (пока не используется в грузоподъёмности, но считаем)
        public double TotalWeight
        {
            get
            {
                double sum = 0;
                foreach (var item in _slots.Values)
                    sum += item.TotalWeight;
                return sum;
            }
        }
    }
}