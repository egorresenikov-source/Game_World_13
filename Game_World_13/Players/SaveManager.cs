using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Game_World_13.Data;
using Game_World_13.Mechanics.Level_Player.Character;
using Game_World_13.World.Locations;
using Game_World_13.Mechanics.Item;

namespace Game_World_13.Players
{
    public static class SaveManager
    {
        public const int FormatVersion = 1;

        private static readonly string SaveDir = ResolveSaveDir();

        // Ищет Players/Saves в проекте. Если не нашли (собранный exe) — рядом с exe.
        private static string ResolveSaveDir()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);

            while (dir != null)
            {
                if (Directory.Exists(Path.Combine(dir.FullName, "Players")))
                    return Path.Combine(dir.FullName, "Players", "Saves");

                dir = dir.Parent;
            }

            return Path.Combine(AppContext.BaseDirectory, "Saves");
        }

        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() }
        };

        public static string GetPath(string characterName)
            => Path.Combine(SaveDir, Sanitize(characterName) + ".json");

        public static bool Exists(string characterName) => File.Exists(GetPath(characterName));

        // Записать персонажа на диск.
        public static void Save(PlayerCharacter c)
        {
            Directory.CreateDirectory(SaveDir);

            var data = new SaveData
            {
                Version = FormatVersion,
                SavedAt = DateTime.Now,
                Name = c.Name,
                Gender = c.Gender,
                Race = c.Race,
                Difficulty = c.Difficulty,
                CreationMethod = c.CreationMethod,
                HP = c.HP,
                Stability = c.Stability,
                Hunger = c.Hunger,
                Thirst = c.Thirst,
                Fatigue = c.Fatigue,
                HoursWithoutFood = c.HoursWithoutFood,
                HoursWithoutWater = c.HoursWithoutWater,
                Credits = c.Credits,
                PositiveTraits = c.PositiveTraits.Select(t => t.Id).ToList(),
                NegativeTraits = c.NegativeTraits.Select(t => t.Id).ToList(),
                Phobias = new List<string>(c.Phobias),
                LocationId = c.CurrentLocation?.Id ?? "",
                ZoneId = c.CurrentZoneId,
                TotalHours = c.TotalHours,
                TotalMinutes = c.TotalMinutes,

                Zones = c.CurrentLocation?.Zones.Select(z => new ZoneSave
                {
                    Id = z.Id,
                    Items = z.Contents.Select(ToSave).ToList(),
                    Machines = z.Machines.Select(m => new MachineSave
                    {
                        Id = m.Id,
                        Durability = m.Durability,
                        IsRunning = m.IsRunning,
                        Fuel = m.Fuel
                    }).ToList()
                }).ToList() ?? new(),

                // Всё, что несём, живёт внутри экипировки. Отдельный Inventory не пишем.
                Equipment = c.Equipment.GetAll()
                    .Select(e => new EquipSave
                    {
                        Slot = e.Slot,
                        Id = e.Item.Id,
                        Quantity = e.Item.Quantity,
                        Durability = e.Item.Durability,
                        Contents = e.Item.Contents.Select(ToSave).ToList()
                    }).ToList()
            };

            File.WriteAllText(GetPath(c.Name), JsonSerializer.Serialize(data, Options));
        }

        // Все сохранения с диска. Битые файлы попадают в список с Data = null.
        public static List<SaveEntry> GetAll()
        {
            var result = new List<SaveEntry>();
            if (!Directory.Exists(SaveDir)) return result;

            foreach (string path in Directory.GetFiles(SaveDir, "*.json").OrderBy(p => p))
            {
                result.Add(new SaveEntry
                {
                    FilePath = path,
                    FileName = Path.GetFileName(path),
                    Data = TryRead(path)
                });
            }

            return result;
        }

        public static void Delete(string path)
        {
            if (File.Exists(path)) File.Delete(path);
        }

        // Собрать персонажа из снимка.
        public static PlayerCharacter? Restore(SaveData data)
        {
            if (data.Version > FormatVersion) return null;

            var c = new PlayerCharacter
            {
                Name = data.Name,
                Gender = data.Gender,
                Race = data.Race,
                Difficulty = data.Difficulty,
                CreationMethod = data.CreationMethod
            };

            // Характеристики берём из расы, а не из файла.
            c.Stats = new Dictionary<Characteristic, int>(RaceDatabase.GetRace(data.Race).BaseStats);

            foreach (string id in data.PositiveTraits)
            {
                var trait = TraitDatabase.GetTrait(id);
                if (trait != null && trait.Type == TraitType.Positive) c.PositiveTraits.Add(trait);
            }

            foreach (string id in data.NegativeTraits)
            {
                var trait = TraitDatabase.GetTrait(id);
                if (trait != null && trait.Type == TraitType.Negative) c.NegativeTraits.Add(trait);
            }

            c.Phobias = new List<string>(data.Phobias);
            c.Credits = data.Credits;
            c.Stability = data.Stability;
            c.Hunger = data.Hunger;
            c.Thirst = data.Thirst;
            c.Fatigue = data.Fatigue;
            c.HoursWithoutFood = data.HoursWithoutFood;
            c.HoursWithoutWater = data.HoursWithoutWater;

            // Надетое и то, что в руках — вместе с количеством и содержимым
            foreach (var saved in data.Equipment)
            {
                if (!ItemDatabase.Has(saved.Id)) continue;

                var item = ItemDatabase.Create(saved.Id, Math.Max(1, saved.Quantity));
                item.Durability = Math.Clamp(saved.Durability, 0, item.MaxDurability);

                foreach (var inner in saved.Contents)
                {
                    var content = FromSave(inner);
                    if (content != null) item.Contents.Add(content);
                }

                c.Equipment.Equip(saved.Slot, item);
            }

            c.ApplyTraitEffects();                      // MaxHP пересчитывается из черт
            c.HP = Math.Clamp(data.HP, 0, c.MaxHP);     // текущее HP — из файла

            // Старые сейвы знали только часы
            c.TotalMinutes = data.TotalMinutes > 0 ? data.TotalMinutes : data.TotalHours * 60;
            c.CurrentLocation = LocationDatabase.Create(data.LocationId);
            c.CurrentZoneId = data.ZoneId;

            // Старые сейвы без зоны — ставим в первую
            if (c.CurrentLocation.FindZone(c.CurrentZoneId) == null)
                c.CurrentZoneId = c.CurrentLocation.Zones[0].Id;

            // То, что лежит в зонах — вместе с содержимым брошенных сумок и одежды
            foreach (var saved in data.Zones)
            {
                var zone = c.CurrentLocation.FindZone(saved.Id);
                if (zone == null) continue;

                zone.Contents.Clear();
                foreach (var item in saved.Items)
                {
                    var restored = FromSave(item);
                    if (restored != null) zone.Contents.Add(restored);
                }

                // Состояние установок накладывается поверх созданных базой
                foreach (var state in saved.Machines)
                {
                    var machine = zone.Machines.Find(m => m.Id == state.Id);
                    if (machine == null) continue;

                    machine.Durability = Math.Clamp(state.Durability, 0, machine.MaxDurability);
                    machine.Fuel = Math.Clamp(state.Fuel, 0, machine.FuelCapacity);
                    machine.IsRunning = state.IsRunning;
                }
            }

            return c;
        }

        // Предмет → снимок, вместе со всем содержимым.
        private static ItemSave ToSave(ItemData item) => new ItemSave
        {
            Id = item.Id,
            Quantity = item.Quantity,
            Durability = item.Durability,
            Contents = item.Contents.Select(ToSave).ToList()
        };

        // Снимок → предмет, вместе со всем содержимым.
        private static ItemData? FromSave(ItemSave saved)
        {
            if (saved.Quantity <= 0 || !ItemDatabase.Has(saved.Id)) return null;

            var item = ItemDatabase.Create(saved.Id, saved.Quantity);
            item.Durability = Math.Clamp(saved.Durability, 0, item.MaxDurability);

            foreach (var inner in saved.Contents)
            {
                var content = FromSave(inner);
                if (content != null) item.Contents.Add(content);
            }

            return item;
        }

        private static SaveData? TryRead(string path)
        {
            try
            {
                var data = JsonSerializer.Deserialize<SaveData>(File.ReadAllText(path), Options);
                if (data == null || string.IsNullOrWhiteSpace(data.Name)) return null;
                return data;
            }
            catch
            {
                return null;
            }
        }

        private static string Sanitize(string name)
        {
            char[] invalid = Path.GetInvalidFileNameChars();
            string clean = new string(name.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray()).Trim();

            if (clean.Length > 40) clean = clean.Substring(0, 40);
            return string.IsNullOrWhiteSpace(clean) ? "character" : clean;
        }

        public static string SavesDirectory => SaveDir;
    }
}