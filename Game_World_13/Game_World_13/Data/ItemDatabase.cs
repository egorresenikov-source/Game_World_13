using System.Collections.Generic;
using System.Linq;
using Game_World_13.Mechanics.Item;

namespace Game_World_13.Data
{
    public static class ItemDatabase
    {
        private static readonly Dictionary<string, ItemData> _items = new()
        {
            ["food"] = new ItemData { Id = "food", Name = "Еда (порция)", Category = ItemCategory.Consumable, Weight = 0.5, Description = "Сухой паёк. Восстанавливает сытость." },
            ["water"] = new ItemData { Id = "water", Name = "Вода (1 л)", Category = ItemCategory.Consumable, Weight = 1.0, Description = "Чистая вода." },
            ["bandage"] = new ItemData { Id = "bandage", Name = "Бинт", Category = ItemCategory.Medicine, Weight = 0.1, Description = "Останавливает кровотечение." },
            ["medkit"] = new ItemData { Id = "medkit", Name = "Аптечка", Category = ItemCategory.Medicine, Weight = 0.2, Description = "Полевой набор. Лечит лёгкие раны." },

            ["pistol"] = new ItemData { Id = "pistol", Name = "Пистолет", Category = ItemCategory.Weapon, Weight = 1.0, Stackable = false, Description = "Требует патроны." },
            ["knife"] = new ItemData { Id = "knife", Name = "Нож", Category = ItemCategory.Weapon, Weight = 0.5, Stackable = false, Description = "Ближний бой и хозяйственные нужды." },
            ["rock"] = new ItemData { Id = "rock", Name = "Камень", Category = ItemCategory.Weapon, Weight = 1.0, Description = "Лучше, чем ничего." },
            ["ammo"] = new ItemData { Id = "ammo", Name = "Патрон", Category = ItemCategory.Ammunition, Weight = 0.02, Description = "Штучный учёт." },

            ["vest"] = new ItemData { Id = "vest", Name = "Бронежилет", Category = ItemCategory.Armor, Weight = 5.0, Stackable = false, Description = "Защита корпуса." },

            ["cotton_jacket"] = new ItemData { Id = "cotton_jacket", Name = "Лёгкая хлопковая куртка", Category = ItemCategory.Cloth, Weight = 0.5, Description = "Ветер, пыль, немного тепла." },
            ["cotton_trousers"] = new ItemData { Id = "cotton_trousers", Name = "Лёгкие хлопковые штаны", Category = ItemCategory.Cloth, Weight = 0.4, Description = "Обычные штаны." },
            ["sneakers"] = new ItemData { Id = "sneakers", Name = "Кроссовки", Category = ItemCategory.Cloth, Weight = 0.6, Description = "Пара." },
            ["socks"] = new ItemData { Id = "socks", Name = "Носки", Category = ItemCategory.Cloth, Weight = 0.05, Description = "Пара. Сухие ноги — не мелочь." },
            ["rags"] = new ItemData { Id = "rags", Name = "Тряпки", Category = ItemCategory.Cloth, Weight = 0.2, Description = "Ветошь. Одежда на крайний случай, сырьё для бинтов." },
            ["tatters"] = new ItemData { Id = "tatters", Name = "Лохмотья", Category = ItemCategory.Cloth, Weight = 0.3, Description = "Хуже некуда." },

            ["metal"] = new ItemData { Id = "metal", Name = "Металл", Category = ItemCategory.Resource, Weight = 1.0, Description = "Материал для крафта и ремонта." }
        };

        /// <summary>Есть ли предмет с таким Id</summary>
        public static bool Has(string id) => _items.ContainsKey(id);

        // Прототип из базы (не менять!)
        public static ItemData Get(string id) => _items[id];

        // Новый экземпляр предмета для инвентаря.
        public static ItemData Create(string id, int quantity = 1)
        {
            var p = _items[id];
            return new ItemData
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Weight = p.Weight,
                Category = p.Category,
                Stackable = p.Stackable,
                Quantity = quantity
            };
        }

        public static List<ItemData> GetAll() => _items.Values.ToList();

        public static List<ItemData> GetByCategory(ItemCategory category)
            => _items.Values.Where(i => i.Category == category).ToList();
    }
}