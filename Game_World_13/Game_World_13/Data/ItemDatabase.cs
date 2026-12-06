using System.Collections.Generic;
using System.Linq;
using Game_World_13.Mechanics.Item;
using Game_World_13.Mechanics.Equipment;

namespace Game_World_13.Data
{
    public static class ItemDatabase
    {
        private static readonly Dictionary<string, ItemData> _items = new()
        {
            // Расходники (без прочности).
            ["food"] = new ItemData { Id = "food", Name = "Еда (порция)", Category = ItemCategory.Consumable, Weight = 0.5, Description = "Сухой паёк. Восстанавливает сытость.", MaxDurability = 0 },
            ["water"] = new ItemData { Id = "water", Name = "Вода (1 л)", Category = ItemCategory.Consumable, Weight = 1.0, Description = "Чистая вода.", MaxDurability = 0 },
            ["bandage"] = new ItemData { Id = "bandage", Name = "Бинт", Category = ItemCategory.Medicine, Weight = 0.1, Description = "Останавливает кровотечение.", MaxDurability = 0 },
            ["medkit"] = new ItemData { Id = "medkit", Name = "Аптечка", Category = ItemCategory.Medicine, Weight = 0.2, Description = "Полевой набор. Лечит лёгкие раны.", MaxDurability = 0 },

            // Оружие. Дальний бой.
            ["pistol"] = new ItemData { Id = "pistol", Name = "Пистолет", Category = ItemCategory.Weapon, Slot = EquipmentSlot.MainHand, Weight = 1.0, Stackable = false, MaxDurability = 50, Description = "Требует патроны." },
            
            // Оружие. Ближний бой.
            ["knife"] = new ItemData { Id = "knife", Name = "Нож", Category = ItemCategory.Weapon, Slot = EquipmentSlot.MainHand, Weight = 0.5, Stackable = false, MaxDurability = 40, Description = "Ближний бой и хозяйственные нужды." },
            ["rock"] = new ItemData { Id = "rock", Name = "Камень", Category = ItemCategory.Weapon, Weight = 1.0, Description = "Лучше, чем ничего.", MaxDurability = 20 },

            // Боеприпасы (без прочности).
            ["ammo"] = new ItemData { Id = "ammo", Name = "Патрон", Category = ItemCategory.Ammunition, Weight = 0.02, Description = "Штучный учёт.", MaxDurability = 0 },

            // Элементы верхней брони.
            ["vest"] = new ItemData { Id = "vest", Name = "Бронежилет", Category = ItemCategory.Armor, Slot = EquipmentSlot.Torso, Weight = 5.0, Stackable = false, MaxDurability = 60, Description = "Защита корпуса." },

            // Элементы простой одежды.
            ["cotton_jacket"] = new ItemData { Id = "cotton_jacket", Name = "Лёгкая хлопковая куртка", Category = ItemCategory.Cloth, Slot = EquipmentSlot.Torso, Weight = 0.5, MaxDurability = 40, Description = "Ветер, пыль, немного тепла." },
            ["cotton_trousers"] = new ItemData { Id = "cotton_trousers", Name = "Лёгкие хлопковые штаны", Category = ItemCategory.Cloth, Slot = EquipmentSlot.Legs, Weight = 0.4, MaxDurability = 35, Description = "Обычные штаны." },
            ["sneakers"] = new ItemData { Id = "sneakers", Name = "Кроссовки", Category = ItemCategory.Cloth, Slot = EquipmentSlot.Feet, Weight = 0.6, MaxDurability = 30, Description = "Пара." },
            ["socks"] = new ItemData { Id = "socks", Name = "Носки", Category = ItemCategory.Cloth, Slot = EquipmentSlot.Socks, Weight = 0.05, MaxDurability = 15, Description = "Пара. Сухие ноги — не мелочь." },
            ["rags"] = new ItemData { Id = "rags", Name = "Тряпки", Category = ItemCategory.Cloth, Weight = 0.2, Description = "Ветошь. Одежда на крайний случай, сырьё для бинтов.", MaxDurability = 10 },
            ["tatters"] = new ItemData { Id = "tatters", Name = "Лохмотья", Category = ItemCategory.Cloth, Weight = 0.3, Description = "Хуже некуда.", MaxDurability = 10 },

            // Материалы (без прочности).
            ["metal"] = new ItemData { Id = "metal", Name = "Металл", Category = ItemCategory.Resource, Weight = 1.0, Description = "Материал для крафта и ремонта.", MaxDurability = 0 },

            // Инструменты (без прочности).
            // Временно... Му-ха-ха.....
            ["needle"] = new ItemData { Id = "needle", Name = "Иголка", Category = ItemCategory.Tool, Weight = 0.01, Description = "Для ремонта одежды. Без неё заплатку не поставить.", MaxDurability = 0 },
        };

        // Есть ли предмет с таким Id.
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
                Quantity = quantity,
                Slot = p.Slot,                 
                MaxDurability = p.MaxDurability,
                Durability = p.MaxDurability
            };
        }

        public static List<ItemData> GetAll() => _items.Values.ToList();

        public static List<ItemData> GetByCategory(ItemCategory category)
            => _items.Values.Where(i => i.Category == category).ToList();
    }
}