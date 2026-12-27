using System.Collections.Generic;
using System.Linq;
using Game_World_13.Mechanics.Item;
using Game_World_13.World.Locations;
using Game_World_13.World.Objects;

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
                        "Гермодверь закрыта аккуратно, изнутри. На стене табличка «Д-13». Полки пусты, но вытерты.",
                        machines: new[]
                        {
                            M("airlock", "Гермодверь Д-13", MachineKind.Airlock, 100, 100)
                        }),

                    Z("living", "Жилая секция",
                        "Койки заправлены. В шкафчике висит одежда. Очаг холодный, но чистый.",
                        safe: true, items: new[]
                        {
                            ("cotton_tshirt", 1), ("cotton_jacket", 1), ("cotton_trousers", 1),
                            ("sneakers", 1), ("socks", 1), ("wool_hat", 1), ("cloth_mask", 1),
                            ("bandage", 2), ("water", 2)
                        },
                        machines: new[]
                        {
                            M("light", "Освещение", MachineKind.Light, 60, 60),
                            M("heating", "Отопление", MachineKind.Heating, 60, 55)
                        }),

                    Z("storage", "Склад",
                        "Стеллажи стоят ровно. Ящики подписаны и закрыты.",
                        fixtures: new[]
                        {
                            Box("crate_wood", new[] { ("food", 3), ("water", 2) }),
                            Box("crate_metal", new[] { ("metal", 5), ("rags", 1) }),
                            Box("shelf_metal", new[] { ("food", 2), ("water", 1), ("fuel_canister", 1) })
                        }),

                     Z("tech", "Техотсек",
                        "Генератор в режиме ожидания, лампочка тлеет. Шкаф заперт, замок целый.",
                        items: new[] 
                        { 
                            ("vest", 1), ("pistol", 1), ("mag_9mm", 2), 
                            ("ammo_9mm", 12), ("medkit", 2), ("metal", 3) 
                        },
                        machines: new[]
                        {
                            M("generator", "Дизель-генератор", MachineKind.Generator, 100, 90,
                                running: true, fuel: 18, fuelCapacity: 20),
                            M("water_plant", "Водоподготовка", MachineKind.WaterPlant, 60, 50),
                            M("air_filter", "Фильтр воздуха", MachineKind.AirFilter, 60, 60)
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
                        "Гермодверь приоткрыта, петля вырвана. Табличка «Д-13» перечёркнута чем-то тёмным.",
                        machines: new[]
                        {
                            M("airlock", "Гермодверь Д-13", MachineKind.Airlock, 100, 45)
                        }),

                    Z("living", "Жилая секция",
                        "Койки перевёрнуты. Шкафчик вскрыт. В очаге спекшийся мусор.",
                        safe: true, items: new[]
                        { ("cotton_tshirt", 1), ("cotton_jacket", 1), ("cotton_trousers", 1), ("sneakers", 1), ("socks", 1), ("wool_hat", 1), ("bandage", 1), ("water", 1) },
                        machines: new[]
                        {
                            M("light", "Освещение", MachineKind.Light, 60, 0),
                            M("heating", "Отопление", MachineKind.Heating, 60, 20)
                        }),

                    Z("storage", "Склад",
                        "Стеллажи покосились. Часть ящиков разбита. Плита обрушилась на дальний ряд.",
                        items: new[] { ("water", 1), ("fuel_canister", 1) },
                        fixtures: new[]
                        {
                            Box("crate_wood", new[] { ("food", 2) }),
                            Box("crate_metal", new[] { ("metal", 2) }),
                            Box("shelf_metal", new (string, int)[0])
                        }),

                    Z("tech", "Техотсек",
                        "Генератор молчит, корпус в подтёках. Шкаф надломлен ломом, но не открыт до конца.",
                        items: new[] 
                        { ("knife", 1), ("pistol", 1), ("mag_9mm", 1), ("ammo_9mm", 6), ("medkit", 1) },
                        machines: new[]
                        {
                            M("generator", "Дизель-генератор", MachineKind.Generator, 100, 35,
                                running: false, fuel: 6, fuelCapacity: 20),
                            M("water_plant", "Водоподготовка", MachineKind.WaterPlant, 60, 0),
                            M("air_filter", "Фильтр воздуха", MachineKind.AirFilter, 60, 25)
                        })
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
                        "Гермодверь сорвана и лежит на полу. От таблички, которая когда-то была, остался только след.",
                        machines: new[]
                        {
                            M("airlock", "Гермодверь Д-13", MachineKind.Airlock, 100, 0)
                        }),

                    Z("living", "Жилая секция",
                        "Койки ободраны до каркаса. Дверца шкафчика вырвана. Очаг залит водой.",
                        safe: true, items: new[] { ("rags", 1), ("bandage", 1) },
                        machines: new[]
                        {
                            M("light", "Освещение", MachineKind.Light, 60, 0),
                            M("heating", "Отопление", MachineKind.Heating, 60, 0)
                        }),

                    Z("storage", "Склад",
                        "Стеллажи повалены. Ящики вскрыты все, до последнего. Плита перекрыла проход.",
                        items: new[] { ("food", 1), ("water", 1), ("fuel_canister", 1) },
                        fixtures: new[]
                        {
                            Box("crate_wood", new (string, int)[0]),
                            Box("shelf_metal", new (string, int)[0])
                        }),

                    Z("tech", "Техотсек",
                        "Генератор разобран на детали. Шкаф пуст, дверца висит на одной петле.",
                        items: new[] { ("rock", 1), ("metal", 5) },
                        machines: new[]
                        {
                            M("generator", "Дизель-генератор", MachineKind.Generator, 100, 0,
                                running: false, fuel: 0, fuelCapacity: 20),
                            M("water_plant", "Водоподготовка", MachineKind.WaterPlant, 60, 0),
                            M("air_filter", "Фильтр воздуха", MachineKind.AirFilter, 60, 0)
                        })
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
            bool safe = false, (string Id, int Count)[]? items = null, ItemData[]? fixtures = null,
            Machine[]? machines = null)
        {
            var zone = new Zone
            {
                Id = id,
                Name = name,
                Description = description,
                IsSafe = safe,
                Contents = items == null
                    ? new List<ItemData>()
                    : items.SelectMany(x => ItemDatabase.CreateMany(x.Id, x.Count)).ToList()
            };

            if (fixtures != null) zone.Contents.AddRange(fixtures);
            if (machines != null) zone.Machines.AddRange(machines);
            return zone;
        }

        // Установка.
        private static Machine M(string id, string name, MachineKind kind,
            int maxDurability, int durability,
            bool running = false, double fuel = 0, double fuelCapacity = 0)
            => new Machine
            {
                Id = id,
                Name = name,
                Kind = kind,
                MaxDurability = maxDurability,
                Durability = durability,
                IsRunning = running,
                Fuel = fuel,
                FuelCapacity = fuelCapacity
            };

        // Хранилище с содержимым.
        private static ItemData Box(string id, (string Id, int Count)[] items)
        {
            var box = ItemDatabase.Create(id, 1);
            foreach (var (itemId, count) in items)
                box.Contents.AddRange(ItemDatabase.CreateMany(itemId, count));
            return box;
        }
    }
}