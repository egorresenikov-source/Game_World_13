using System.Collections.Generic;
using System.Linq;
using Game_World_13.Mechanics.Item;
using Game_World_13.World.Locations;

namespace Game_World_13.Data
{
    public static class LocationDatabase
    {
        // Собирает локацию заново — содержимое всегда свежее... Свежее чем сегодняшний хлеб... Не надо залазить в базу данных локаций... Как и в принципе в любую базу данных... Любители сырого кода... Секреты вынюхиваете?
        public static Location Create(string id) => id switch
        {
            // РАБОЧИЙ
            "delta_working" => new Location
            {
                Id = "delta_working",
                Name = "Рабочий бункер Дельта",
                Description = "Бетон сухой. Свет горит. Кто-то ушёл отсюда в порядке, а не бегом.",
                Zones = new List<Zone>
                {
                    Z("gate", "Входной шлюз",
                        "Гермодверь закрыта аккуратно, изнутри. На стене табличка «Д-13». Полки пусты, но вытерты."),

                    Z("living", "Жилая секция",
                        "Койки заправлены. В шкафчике висит одежда. Очаг холодный, но чистый.",
                        safe: true, items: new[]
                        {
                            ("cotton_tshirt", 1), ("cotton_jacket", 1), ("cotton_trousers", 1),
                            ("sneakers", 1), ("socks", 1), ("wool_hat", 1), ("cloth_mask", 1),
                            ("bandage", 2), ("water", 2)
                        }),

                    Z("storage", "Склад",
                        "Стеллажи стоят ровно. Ящики подписаны и закрыты.",
                        fixtures: new[]
                        {
                            Box("crate_wood", new[] { ("food", 3), ("water", 2) }),
                            Box("crate_metal", new[] { ("metal", 5), ("rags", 1) }),
                            Box("shelf_metal", new[] { ("food", 2), ("water", 1) })
                        }),

                     Z("tech", "Техотсек",
                        "Генератор в режиме ожидания, лампочка тлеет. Шкаф заперт, замок целый.",
                        items: new[] 
                        { 
                            ("vest", 1), ("pistol", 1), ("mag_9mm", 2), 
                            ("ammo_9mm", 12), ("medkit", 2), ("metal", 3) 
                        })
                }
            },

            // ПОВРЕЖДЁННЫЙ
            "delta_damaged" => new Location
            {
                Id = "delta_damaged",
                Name = "Повреждённый бункер Дельта",
                Description = "Свет мёртв. На полу стекло и следы обуви. Не твоей.",
                Zones = new List<Zone>
                {
                    Z("gate", "Входной шлюз",
                        "Гермодверь приоткрыта, петля вырвана. Табличка «Д-13» перечёркнута чем-то тёмным."),

                    Z("living", "Жилая секция",
                        "Койки перевёрнуты. Шкафчик вскрыт. В очаге спекшийся мусор.",
                        safe: true, items: new[]
                        { ("cotton_tshirt", 1), ("cotton_jacket", 1), ("cotton_trousers", 1), ("sneakers", 1), ("socks", 1), ("wool_hat", 1), ("bandage", 1), ("water", 1) }),

                    Z("storage", "Склад",
                        "Стеллажи покосились. Часть ящиков разбита. Плита обрушилась на дальний ряд.",
                        items: new[] { ("water", 1) },
                        fixtures: new[]
                        {
                            Box("crate_wood", new[] { ("food", 2) }),
                            Box("crate_metal", new[] { ("metal", 2) }),
                            Box("shelf_metal", new (string, int)[0])
                        }),

                    Z("tech", "Техотсек",
                        "Генератор молчит, корпус в подтёках. Шкаф надломлен ломом, но не открыт до конца.",
                        items: new[] 
                        { ("knife", 1), ("pistol", 1), ("mag_9mm", 1), ("ammo_9mm", 6), ("medkit", 1) })
                }
            },

            // ОГРАБЛЕННЫЙ
            "delta_looted" => new Location
            {
                Id = "delta_looted",
                Name = "Ограбленный бункер Дельта",
                Description = "Здесь были до тебя и ушли со всем, что могли нести.",
                Zones = new List<Zone>
                {
                    Z("gate", "Входной шлюз",
                        "Гермодверь сорвана и лежит на полу. От таблички, которая когда-то была, остался только след."),

                    Z("living", "Жилая секция",
                        "Койки ободраны до каркаса. Дверца шкафчика вырвана. Очаг залит водой.",
                        safe: true, items: new[] { ("rags", 1), ("bandage", 1) }),

                    Z("storage", "Склад",
                        "Стеллажи повалены. Ящики вскрыты все, до последнего. Плита перекрыла проход.",
                        items: new[] { ("food", 1), ("water", 1) },
                        fixtures: new[]
                        {
                            Box("crate_wood", new (string, int)[0]),
                            Box("shelf_metal", new (string, int)[0])
                        }),

                    Z("tech", "Техотсек",
                        "Генератор разобран на детали. Шкаф пуст, дверца висит на одной петле.",
                        items: new[] { ("rock", 1), ("metal", 1) })
                }
            },

            // СЕКРЕТНАЯ
            "gamehub" => new Location
            {
                Id = "gamehub",
                Name = "GameHub",
                Description = "Здесь нет пыли.",
                ShowTime = false,
                IsSecret = true,
                Zones = new List<Zone>
                {
                    new Zone { Id = "hub", Name = "", Description = "Ты не помнишь, как здесь оказался." }
                }
            },

            _ => Create("delta_looted")
        };

        // Короткий конструктор зоны.
        private static Zone Z(string id, string name, string description,
            bool safe = false, (string Id, int Count)[]? items = null, ItemData[]? fixtures = null)
        {
            var zone = new Zone
            {
                Id = id,
                Name = name,
                Description = description,
                IsSafe = safe,
                Contents = items == null
                    ? new List<ItemData>()
                    : items.Select(x => ItemDatabase.Create(x.Id, x.Count)).ToList()
            };

            if (fixtures != null) zone.Contents.AddRange(fixtures);
            return zone;
        }

        // Хранилище с содержимым.
        private static ItemData Box(string id, (string Id, int Count)[] items)
        {
            var box = ItemDatabase.Create(id, 1);
            foreach (var (itemId, count) in items)
                box.Contents.Add(ItemDatabase.Create(itemId, count));
            return box;
        }
    }
}