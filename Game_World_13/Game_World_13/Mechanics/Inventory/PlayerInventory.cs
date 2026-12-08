using System;
using System.Collections.Generic;
using System.Linq;
using Game_World_13.Mechanics.Equipment;
using Game_World_13.Mechanics.Item;

namespace Game_World_13.Mechanics.Inventory
{
    // Не хранилище, а представление: карманы, руки и всё, что внутри них.
    public class PlayerInventory
    {
        private EquipmentSet? _equipment;

        public void Bind(EquipmentSet equipment) => _equipment = equipment;

        public List<ItemData> Containers =>
            _equipment?.GetAll()
                .Where(e => e.Slot != EquipmentSlot.MainHand
                         && e.Slot != EquipmentSlot.OffHand
                         && e.Item.PocketCapacity > 0)
                .Select(e => e.Item)
                .ToList() ?? new List<ItemData>();

        public List<ItemData> InHands
        {
            get
            {
                var list = new List<ItemData>();
                if (_equipment == null) return list;

                var main = _equipment.Get(EquipmentSlot.MainHand);
                var off = _equipment.Get(EquipmentSlot.OffHand);
                if (main != null) list.Add(main);
                if (off != null) list.Add(off);
                return list;
            }
        }

        public bool HandsFree =>
            _equipment != null &&
            (_equipment.Get(EquipmentSlot.MainHand) == null ||
             _equipment.Get(EquipmentSlot.OffHand) == null);

        // Всё, что несём, включая содержимое снятой одежды в руках.
        public List<ItemData> Items
        {
            get
            {
                var list = new List<ItemData>(InHands);
                foreach (var c in Containers) AddDeep(c.Contents, list);
                foreach (var h in InHands) AddDeep(h.Contents, list);
                return list;
            }
        }

        private static void AddDeep(List<ItemData> source, List<ItemData> acc)
        {
            foreach (var i in source)
            {
                acc.Add(i);
                AddDeep(i.Contents, acc);
            }
        }

        // Все списки содержимого, до которых можем дотянуться.
        private List<List<ItemData>> AllHolders()
        {
            var acc = new List<List<ItemData>>();
            foreach (var c in Containers) CollectHolders(c.Contents, acc);
            foreach (var h in InHands) CollectHolders(h.Contents, acc);
            return acc;
        }

        private static void CollectHolders(List<ItemData> source, List<List<ItemData>> acc)
        {
            acc.Add(source);
            foreach (var i in source) CollectHolders(i.Contents, acc);
        }

        public double TotalWeight => Items.Sum(i => i.TotalWeight);

        public double FreeSpaceIn(ItemData container) => container.FreeSpace;

        public double FreeSpaceFor(ItemData item)
        {
            double best = 0;
            foreach (var c in Containers)
                if (c.Accepts(item)) best = Math.Max(best, FreeSpaceIn(c));
            return best;
        }

        public double LargestFreeSpace =>
            Containers.Count == 0 ? 0 : Containers.Max(c => FreeSpaceIn(c));

        public int CountOf(string id) => Items.Where(i => i.Id == id).Sum(i => i.Quantity);
        public bool Has(string id, int count = 1) => CountOf(id) >= count;
        public ItemData? Find(string id) => Items.FirstOrDefault(i => i.Id == id);

        private ItemData? FindSpaceFor(ItemData item)
        {
            foreach (var c in Containers)
                if (c.Accepts(item) && item.TotalWeight <= FreeSpaceIn(c) + 0.0001)
                    return c;
            return null;
        }

        private void PutInto(ItemData container, ItemData item)
        {
            var existing = item.Stackable
                ? container.Contents.FirstOrDefault(x => x.Id == item.Id && x.Durability == item.Durability)
                : null;

            if (existing != null) existing.Quantity += item.Quantity;
            else container.Contents.Add(item);
        }

        public bool Add(ItemData item)
        {
            if (item.Quantity <= 0 || _equipment == null) return false;

            var container = FindSpaceFor(item);
            if (container != null) { PutInto(container, item); return true; }

            if (_equipment.Get(EquipmentSlot.MainHand) == null)
            { _equipment.Equip(EquipmentSlot.MainHand, item); return true; }

            if (_equipment.Get(EquipmentSlot.OffHand) == null)
            { _equipment.Equip(EquipmentSlot.OffHand, item); return true; }

            if (item.Quantity <= 0 || item.IsFixed || _equipment == null) return false;

            return false;
        }

        public bool AddToContainer(ItemData item, ItemData container)
        {
            if (!container.Accepts(item)) return false;

            double free = FreeSpaceIn(container);
            if (container.Contents.Contains(item)) free += item.TotalWeight;
            if (item.TotalWeight > free + 0.0001) return false;

            if (!ExtractInstance(item)) return false;

            PutInto(container, item);
            return true;
        }

        public bool ExtractInstance(ItemData item)
        {
            if (_equipment == null) return false;

            if (ReferenceEquals(_equipment.Get(EquipmentSlot.MainHand), item))
            { _equipment.Unequip(EquipmentSlot.MainHand); return true; }

            if (ReferenceEquals(_equipment.Get(EquipmentSlot.OffHand), item))
            { _equipment.Unequip(EquipmentSlot.OffHand); return true; }

            foreach (var holder in AllHolders())
                if (holder.Remove(item)) return true;

            return false;
        }

        public List<ItemData> Extract(string id, int count)
        {
            var result = new List<ItemData>();
            int taken = 0;

            foreach (var hand in InHands.ToList())
            {
                if (taken >= count || hand.Id != id) continue;

                int take = Math.Min(hand.Quantity, count - taken);
                if (take == hand.Quantity) { ExtractInstance(hand); result.Add(hand); }
                else { hand.Quantity -= take; result.Add(hand.Clone(take)); }
                taken += take;
            }

            foreach (var holder in AllHolders())
            {
                for (int i = holder.Count - 1; i >= 0 && taken < count; i--)
                {
                    if (holder[i].Id != id) continue;

                    int take = Math.Min(holder[i].Quantity, count - taken);
                    if (take == holder[i].Quantity)
                    { result.Add(holder[i]); holder.RemoveAt(i); }
                    else
                    { holder[i].Quantity -= take; result.Add(holder[i].Clone(take)); }
                    taken += take;
                }
            }

            return result;
        }

        public int Remove(string id, int count = 1) => Extract(id, count).Sum(i => i.Quantity);

        public void Clear()
        {
            foreach (var holder in AllHolders()) holder.Clear();
        }
    }
}