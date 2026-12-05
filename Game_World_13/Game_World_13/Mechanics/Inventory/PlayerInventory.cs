using System;
using System.Collections.Generic;
using System.Linq;
using Game_World_13.Mechanics.Item;

namespace Game_World_13.Mechanics.Inventory
{
    // Контейнер предметов. Только данные — лимиты проверяет персонаж.
    public class PlayerInventory
    {
        public List<ItemData> Items { get; set; } = new();

        // Вес всего, что несёт персонаж.
        public double TotalWeight => Items.Sum(i => i.TotalWeight);

        public int CountOf(string id) => Items.Where(i => i.Id == id).Sum(i => i.Quantity);

        public bool Has(string id, int count = 1) => CountOf(id) >= count;

        public ItemData? Find(string id) => Items.FirstOrDefault(i => i.Id == id);

        // Добавить предмет. Стакающиеся складываются в одну пачку.
        public void Add(ItemData item)
        {
            if (item.Quantity <= 0) return;

            if (item.Stackable)
            {
                var existing = Find(item.Id);
                if (existing != null)
                {
                    existing.Quantity += item.Quantity;
                    return;
                }
            }

            Items.Add(item);
        }

        // Убрать количество. Возвращает, сколько реально убрали.
        public int Remove(string id, int count = 1)
        {
            int removed = 0;

            for (int i = Items.Count - 1; i >= 0 && removed < count; i--)
            {
                if (Items[i].Id != id) continue;

                int take = Math.Min(Items[i].Quantity, count - removed);
                Items[i].Quantity -= take;
                removed += take;

                if (Items[i].Quantity <= 0) Items.RemoveAt(i);
            }

            return removed;
        }

        public void Clear() => Items.Clear();
    }
}