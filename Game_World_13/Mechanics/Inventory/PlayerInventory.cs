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

        // Обойма или оружие: внутри патроны уже снаряжены, россыпью их не считать.
        private static bool IsSealed(ItemData item)
            => item.Category == ItemCategory.Magazine
            || item.AllowedCategories.Contains(ItemCategory.Magazine);

        // Только то, что лежит свободно, минуя снаряжённые обоймы и стволы.
        public List<ItemData> LooseItems()
        {
            var list = new List<ItemData>(InHands);
            foreach (var holder in LooseHolders()) list.AddRange(holder);
            return list;
        }

        private List<List<ItemData>> LooseHolders()
        {
            var acc = new List<List<ItemData>>();
            foreach (var c in Containers) CollectLoose(c.Contents, acc);
            foreach (var h in InHands) CollectLoose(h.Contents, acc);
            return acc;
        }

        private static void CollectLoose(List<ItemData> source, List<List<ItemData>> acc)
        {
            acc.Add(source);
            foreach (var i in source)
            {
                if (IsSealed(i)) continue;
                CollectLoose(i.Contents, acc);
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

        public int CountOf(string id, bool looseOnly = false)
            => (looseOnly ? LooseItems() : Items).Where(i => i.Id == id).Sum(i => i.Quantity);

        public bool Has(string id, int count = 1) => CountOf(id) >= count;
        public ItemData? Find(string id) => Items.FirstOrDefault(i => i.Id == id);

        private void PutInto(ItemData container, ItemData item)
        {
            var existing = item.Stackable
                ? container.Contents.FirstOrDefault(x => x.Id == item.Id && x.Durability == item.Durability)
                : null;

            if (existing != null) existing.Quantity += item.Quantity;
            else container.Contents.Add(item);
        }

        // Уложить предмет: карманы вмещают пачку, рука — ровно одну штуку. (Сорян, но по другому пока, что не придумали... Знаю, знаю, что один патрон в одну руку, а тем более патрон 9мм... Начинаю готовиться к комментариям по типу: "У вас получается один патрон 9мм как и один стержень реактора размером одинаковые.")
        // Возвращает, сколько штук удалось уложить.
        public int Add(ItemData item)
        {
            if (item.Quantity <= 0 || item.IsFixed || _equipment == null) return 0;

            // Нестакуемое не может лежать пачкой — раскладываем по одному экземпляру
            if (!item.Stackable && item.Quantity > 1)
            {
                int total = 0;
                for (int i = 0; i < item.Quantity; i++)
                {
                    int got = Add(item.Clone(1));
                    total += got;
                    if (got == 0) break;
                }
                return total;
            }

            double unit = item.TotalWeight / item.Quantity;
            int remaining = item.Quantity;
            int placed = 0;

            // Карманы и рюкзаки — сколько влезет
            foreach (var container in Containers)
            {
                if (remaining <= 0) break;
                if (!container.Accepts(item)) continue;

                int fit = unit > 0
                    ? (int)Math.Floor((FreeSpaceIn(container) + 0.0001) / unit)
                    : remaining;

                int take = Math.Min(remaining, fit);
                if (take <= 0) continue;

                PutInto(container, item.Clone(take));
                remaining -= take;
                placed += take;
            }

            // Руки — строго по одной штуке
            while (remaining > 0)
            {
                EquipmentSlot? slot = null;
                if (_equipment.Get(EquipmentSlot.MainHand) == null) slot = EquipmentSlot.MainHand;
                else if (_equipment.Get(EquipmentSlot.OffHand) == null) slot = EquipmentSlot.OffHand;

                if (slot == null) break;

                _equipment.Equip(slot.Value, item.Clone(1));
                remaining--;
                placed++;
            }

            return placed;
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

        // Забрать количество по Id. looseOnly — не трогать снаряжённые обоймы.
        public List<ItemData> Extract(string id, int count, bool looseOnly = false)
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

            var holders = looseOnly ? LooseHolders() : AllHolders();

            foreach (var holder in holders)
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