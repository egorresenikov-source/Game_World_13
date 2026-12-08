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
            ["food"] = new ItemData 
            { 
              Id = "food", 
              Name = "Еда (порция)", 
              Category = ItemCategory.Consumable, 
              Size = ItemSize.Small, 
              Weight = 0.5, 
              MaxDurability = 0,
              Description = "Сухой паёк. Восстанавливает сытость."
            },

            ["water"] = new ItemData 
            { 
              Id = "water", 
              Name = "Вода (1 л)", 
              Category = ItemCategory.Consumable, 
              Size = ItemSize.Medium, 
              Weight = 1.0, 
              MaxDurability = 0,
              Description = "Чистая вода."
            },

            ["bandage"] = new ItemData 
            { 
              Id = "bandage", 
              Name = "Бинт", 
              Category = ItemCategory.Medicine, 
              Size = ItemSize.Tiny, 
              Weight = 0.1, 
              Description = "Останавливает кровотечение.", 
              MaxDurability = 0 
            },

            ["medkit"] = new ItemData 
            { 
              Id = "medkit", 
              Name = "Аптечка", 
              Category = ItemCategory.Medicine, 
              Size = ItemSize.Small, 
              Weight = 0.2,
              Description = "Полевой набор. Лечит лёгкие раны.", 
              MaxDurability = 0 
            },

            // Оружие. Дальний бой.
            ["pistol"] = new ItemData 
            { 
              Id = "pistol", 
              Name = "Пистолет", 
              Category = ItemCategory.Weapon, 
              Slot = EquipmentSlot.MainHand, 
              Size = ItemSize.Small, 
              Weight = 1.0, 
              Stackable = false, 
              MaxDurability = 50, 
              Description = "Требует патроны." 
            },

            // Оружие. Ближний бой.
            ["knife"] = new ItemData 
            { 
              Id = "knife", 
              Name = "Нож", 
              Category = ItemCategory.Weapon, 
              Slot = EquipmentSlot.MainHand, 
              Size = ItemSize.Small, 
              Weight = 0.5, 
              Stackable = false, 
              MaxDurability = 40, 
              Description = "Ближний бой и хозяйственные нужды." 
            },

            ["rock"] = new ItemData 
            { 
              Id = "rock", 
              Name = "Камень", 
              Category = ItemCategory.Weapon, 
              Slot = EquipmentSlot.MainHand, 
              Size = ItemSize.Medium, 
              Weight = 1.0, 
              Description = "Лучше, чем ничего.", 
              MaxDurability = 20 
            },

            // Боеприпасы (без прочности).
            ["ammo"] = new ItemData 
            { 
              Id = "ammo", 
              Name = "Патрон", 
              Category = ItemCategory.Ammunition, 
              Size = ItemSize.Tiny, 
              Weight = 0.02, 
              Description = "Штучный учёт.", 
              MaxDurability = 0 
            },

            ["vest"] = new ItemData
            {
                Id = "vest",
                Name = "Бронежилет",
                Category = ItemCategory.Armor,
                Slot = EquipmentSlot.ArmorTorso,
                Size = ItemSize.Large,
                Weight = 5.0,
                Stackable = false,
                MaxDurability = 60,
                PocketCapacity = 5.0,
                MaxItemSize = ItemSize.Small,
                AllowedCategories = new List<ItemCategory> { ItemCategory.Ammunition },
                Description = "Защита корпуса. Разгрузка на 5 кг — только патроны."
            },

            // Элементы простой одежды.
            ["cotton_jacket"] = new ItemData 
            { 
              Id = "cotton_jacket", 
              Name = "Лёгкая хлопковая куртка", 
              Category = ItemCategory.Cloth, 
              Slot = EquipmentSlot.OuterTorso, 
              Size = ItemSize.Large, 
              Weight = 0.5, 
              MaxDurability = 40, 
              PocketCapacity = 2.0, 
              MaxItemSize = ItemSize.Medium, 
              Description = "Ветер, пыль, немного тепла. Карманы на 2 кг." 
            },

            ["cotton_trousers"] = new ItemData 
            { 
              Id = "cotton_trousers", 
              Name = "Лёгкие хлопковые штаны", 
              Category = ItemCategory.Cloth, 
              Slot = EquipmentSlot.Legs, 
              Size = ItemSize.Medium, 
              Weight = 0.4, 
              MaxDurability = 35, 
              PocketCapacity = 1.0, 
              MaxItemSize = ItemSize.Small, 
              Description = "Обычные штаны. Карманы на 1 кг." 
            },

            ["sneakers"] = new ItemData 
            { 
              Id = "sneakers", 
              Name = "Кроссовки", 
              Category = ItemCategory.Cloth, 
              Slot = EquipmentSlot.Feet, 
              Size = ItemSize.Medium, 
              Weight = 0.6, 
              MaxDurability = 30, 
              PocketCapacity = 0.2, 
              MaxItemSize = ItemSize.Tiny, 
              Description = "Пара кроссовок. Мелочи под стельками нет..." 
            },

            ["socks"] = new ItemData 
            { 
              Id = "socks", 
              Name = "Носки", 
              Category = ItemCategory.Cloth, 
              Slot = EquipmentSlot.Socks, 
              Size = ItemSize.Small, 
              Weight = 0.05, 
              MaxDurability = 15, 
              Description = "Пара. Сухие ноги — не мелочь." 
            },

            ["rags"] = new ItemData 
            { 
              Id = "rags", 
              Name = "Тряпки", 
              Category = ItemCategory.Cloth, 
              Slot = EquipmentSlot.InnerTorso, 
              Size = ItemSize.Medium, 
              Weight = 0.2, 
              MaxDurability = 10, 
              PocketCapacity = 0.2, 
              MaxItemSize = ItemSize.Tiny, 
              Description = "Ветошь. Одежда на крайний случай, сырьё для заплаток." 
            },

            ["tatters"] = new ItemData 
            { 
              Id = "tatters", 
              Name = "Лохмотья", 
              Category = ItemCategory.Cloth, 
              Slot = EquipmentSlot.OuterTorso, 
              Size = ItemSize.Medium, 
              Weight = 0.3, 
              MaxDurability = 10, 
              PocketCapacity = 0.3, 
              MaxItemSize = ItemSize.Tiny, 
              Description = "Хуже некуда. Одна прореха на 0.3 кг." 
            },

            // Материалы (без прочности).
            ["metal"] = new ItemData 
            { 
              Id = "metal", 
              Name = "Металл", 
              Category = ItemCategory.Resource, 
              Size = ItemSize.Medium, 
              Weight = 1.0, 
              Description = "Материал для крафта и ремонта.", MaxDurability = 0 
            },

            // Инструменты (без прочности).
            // Временно... Му-ха-ха.....
            ["needle"] = new ItemData 
            { 
              Id = "needle", 
              Name = "Иголка", 
              Category = ItemCategory.Tool, 
              Size = ItemSize.Tiny, 
              Weight = 0.01,  
              MaxDurability = 0,
              Description = "Для ремонта одежды. Без неё заплатку не поставить.",
            },

            // Нательный слой, голова, лицо.
            ["cotton_tshirt"] = new ItemData 
            { 
              Id = "cotton_tshirt", 
              Name = "Хлопковая футболка", 
              Category = ItemCategory.Cloth, 
              Slot = EquipmentSlot.InnerTorso, 
              Size = ItemSize.Small, 
              Weight = 0.2, 
              MaxDurability = 25, 
              Description = "Греет душу... И скрывает наготу... Это всё... Карманов нет. :(" 
            },

            
            ["wool_hat"] = new ItemData 
            { 
              Id = "wool_hat", 
              Name = "Вязаная шапка", 
              Category = ItemCategory.Cloth, 
              Slot = EquipmentSlot.Head, 
              Size = ItemSize.Small, 
              Weight = 0.1, 
              MaxDurability = 20, 
              Description = "Голова в тепле... Уши тоже... Береги уши, а то простудишь." 
            },

            
            ["cloth_mask"] = new ItemData 
            { 
              Id = "cloth_mask", 
              Name = "Тканевая маска", 
              Category = ItemCategory.Mask, 
              Slot = EquipmentSlot.Mask, 
              Size = ItemSize.Small, 
              Weight = 0.1, 
              MaxDurability = 15, 
              Description = "Пыль и ветер. От химии не спасёт." 
            },

            // Рюкзаки. Дают место.
            ["backpack_tactical"] = new ItemData 
            { 
              Id = "backpack_tactical", 
              Name = "Тактический рюкзак", 
              Category = ItemCategory.Cloth, 
              Slot = EquipmentSlot.Back, 
              Size = ItemSize.Large, 
              Weight = 1.5, 
              Stackable = false, 
              MaxDurability = 50, 
              PocketCapacity = 10.0, 
              MaxItemSize = ItemSize.Large, 
              Description = "Вмещает 10 кг, вплоть до крупного." 
            },

            ["backpack_tourist"] = new ItemData 
            { 
              Id = "backpack_tourist", 
              Name = "Туристический рюкзак", 
              Category = ItemCategory.Cloth, 
              Slot = EquipmentSlot.Back, 
              Size = ItemSize.Large, 
              Weight = 2.0, 
              Stackable = false, 
              MaxDurability = 45, 
              PocketCapacity = 15.0, 
              MaxItemSize = ItemSize.Large, 
              Description = "Вмещает 15 кг, вплоть до крупного." 
            },

            ["backpack_expedition"] = new ItemData 
            { 
              Id = "backpack_expedition", 
              Name = "Экспедиционный рюкзак", 
              Category = ItemCategory.Cloth, 
              Slot = EquipmentSlot.Back, 
              Size = ItemSize.Huge, 
              Weight = 3.0, 
              Stackable = false, 
              MaxDurability = 40, 
              PocketCapacity = 20.0, 
              MaxItemSize = ItemSize.Huge, 
              Description = "Вмещает 20 кг, вплоть до громоздкого." 
            },

            // Хранилища. Поднять нельзя, только открыть.
            ["crate_wood"] = new ItemData
            {
                Id = "crate_wood",
                Name = "Деревянный ящик",
                Category = ItemCategory.Furniture,
                Size = ItemSize.Huge,
                Weight = 8.0,
                Stackable = false,
                IsFixed = true,
                MaxDurability = 30,
                PocketCapacity = 30.0,
                MaxItemSize = ItemSize.Large,
                Description = "Доски скрипят, крышка откинута. Вмещает 30 кг."
            },

            ["crate_metal"] = new ItemData
            {
                Id = "crate_metal",
                Name = "Металлический ящик",
                Category = ItemCategory.Furniture,
                Size = ItemSize.Huge,
                Weight = 15.0,
                Stackable = false,
                IsFixed = true,
                MaxDurability = 80,
                PocketCapacity = 50.0,
                MaxItemSize = ItemSize.Large,
                Description = "Сварной, с проушинами под замок. Вмещает 50 кг."
            },

            ["shelf_metal"] = new ItemData
            {
                Id = "shelf_metal",
                Name = "Металлический стеллаж",
                Category = ItemCategory.Furniture,
                Size = ItemSize.Huge,
                Weight = 25.0,
                Stackable = false,
                IsFixed = true,
                MaxDurability = 100,
                PocketCapacity = 60.0,
                MaxItemSize = ItemSize.Huge,
                Description = "Четыре полки, приварен к полу. Вмещает 60 кг."
            },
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
                Quantity = quantity,
                Slot = p.Slot,
                PocketCapacity = p.PocketCapacity,
                AllowedCategories = new List<ItemCategory>(p.AllowedCategories),
                MaxDurability = p.MaxDurability,
                Durability = p.MaxDurability,
                Stackable = p.Stackable && p.Slot == EquipmentSlot.None,
                Size = p.Size,
                IsFixed = p.IsFixed,
                MaxItemSize = p.MaxItemSize
            };
        }

        public static List<ItemData> GetAll() => _items.Values.ToList();

        public static List<ItemData> GetByCategory(ItemCategory category)
            => _items.Values.Where(i => i.Category == category).ToList();
    }
}