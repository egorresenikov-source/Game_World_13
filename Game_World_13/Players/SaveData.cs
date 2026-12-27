using System;
using System.Collections.Generic;
using Game_World_13.Mechanics.Equipment;
using Game_World_13.Mechanics.Level_Player.Character;

namespace Game_World_13.Players
{
    // Снимок персонажа для записи на диск. Только Id и числа!!! По другому будете прощаться со своими сохранениями из старых версий гарантированно.
    public class SaveData
    {
        public int Version { get; set; } = 1;
        public DateTime SavedAt { get; set; }

        public string LocationId { get; set; } = string.Empty;
        public string ZoneId { get; set; } = string.Empty;
        public int TotalHours { get; set; } = 8;    // устарело, для чтения старых файлов
        public int TotalMinutes { get; set; }
        public List<ZoneSave> Zones { get; set; } = new();

        public string Name { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public Race Race { get; set; }
        public Difficulty Difficulty { get; set; }
        public CreationMethod CreationMethod { get; set; }

        public int HP { get; set; }
        public int Stability { get; set; }
        public int Hunger { get; set; }
        public int Thirst { get; set; }
        public int Fatigue { get; set; }
        public int HoursWithoutFood { get; set; }
        public int HoursWithoutWater { get; set; }

        public long Credits { get; set; }

        public List<string> PositiveTraits { get; set; } = new();
        public List<string> NegativeTraits { get; set; } = new();
        public List<string> Phobias { get; set; } = new();

        // Устарело: предметы теперь живут внутри Equipment. Оставлено для чтения старых файлов.
        public List<ItemSave> Inventory { get; set; } = new();

        // Надетое и то, что в руках. Без этого вещи в слотах теряются при загрузке.
        public List<EquipSave> Equipment { get; set; } = new();
    }

    // Снимок предмета. Contents — то, что лежит внутри него.
    public class ItemSave
    {
        public string Id { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int Durability { get; set; }
        public List<ItemSave> Contents { get; set; } = new();
    }

    // Один занятый слот экипировки.
    public class EquipSave
    {
        public EquipmentSlot Slot { get; set; }
        public string Id { get; set; } = string.Empty;
        public int Quantity { get; set; } = 1;
        public int Durability { get; set; }
        public List<ItemSave> Contents { get; set; } = new();
    }

    // Содержимое зоны, которое осталось лежать.
    public class ZoneSave
    {
        public string Id { get; set; } = string.Empty;
        public List<ItemSave> Items { get; set; } = new();

        // В старых сейвах блока нет — тогда остаётся состояние из базы.
        public List<MachineSave> Machines { get; set; } = new();
    }

    // Состояние установки. Название и максимумы берутся из базы локаций.
    public class MachineSave
    {
        public string Id { get; set; } = string.Empty;
        public int Durability { get; set; }
        public bool IsRunning { get; set; }
        public double Fuel { get; set; }
    }

    // Запись в списке сохранений. Data = null — файл битый.
    public class SaveEntry
    {
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public SaveData? Data { get; set; }
    }
}