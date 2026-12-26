using Game_World_13.Data;
using Game_World_13.Effects;
using Game_World_13.Mechanics.Economy;
using Game_World_13.Mechanics.Equipment;
using Game_World_13.Mechanics.Inventory;
using Game_World_13.Mechanics.Item;
using Game_World_13.World.Locations;
using System.Collections.Generic;
using System.Linq;

namespace Game_World_13.Mechanics.Level_Player.Character
{
    // Персонаж игрока.
    public class PlayerCharacter
    {
        // Идентичность.
        public string Name { get; set; }
        public Gender Gender { get; set; }
        public Race Race { get; set; }
        public Difficulty Difficulty { get; set; }
        public CreationMethod CreationMethod { get; set; }

        // Характеристики (0-10)
        public Dictionary<Characteristic, int> Stats { get; set; }

        // Здоровье и состояния.
        public int HP { get; set; }
        public int MaxHP { get; set; }
        public int Stability { get; set; }  // Психика (0-100)
        public int Hunger { get; set; }     // Сытость (0-100)
        public int Thirst { get; set; }     // Вода (0-100)
        public int Fatigue { get; set; }    // Усталость (0-100)

        // Счётчики голода/жажды (для урона по времени)
        public int HoursWithoutFood { get; set; }
        public int HoursWithoutWater { get; set; }

        // Черты.
        public List<Trait> PositiveTraits { get; set; }
        public List<Trait> NegativeTraits { get; set; }
        public List<string> Phobias { get; set; }

        // Инвентарь — представление карманов и рук, не хранилище.
        public PlayerInventory Inventory { get; set; }

        // Экипировка.
        public EquipmentSet Equipment { get; set; }

        // Кошелёк.
        public long Credits { get; set; }

        public PlayerCharacter()
        {
            Stats = new Dictionary<Characteristic, int>();
            PositiveTraits = new List<Trait>();
            NegativeTraits = new List<Trait>();
            Phobias = new List<string>();
            Equipment = new EquipmentSet();
            Inventory = new PlayerInventory();
            Inventory.Bind(Equipment);

            // Значения по умолчанию.
            HP = 20;
            MaxHP = 20;
            Stability = 100;
            Hunger = 100;
            Thirst = 100;
            Fatigue = 0;
            Credits = 0;
        }

        // Начислить креды.
        public void Earn(long amount)
        {
            if (amount > 0) Credits += amount;
        }

        // Списать креды. false — не хватает денег.
        public bool TrySpend(long amount)
        {
            if (amount <= 0 || Credits < amount) return false;
            Credits -= amount;
            return true;
        }

        // Характеристика с учётом черт.
        public int GetStat(Characteristic stat) => EffectCalculator.GetStat(this, stat);

        // Применить эффекты черт. Вызывать после выбора черт.
        public void ApplyTraitEffects()
        {
            MaxHP = EffectCalculator.GetMaxHp(this);
            HP = MaxHP;
        }

        // Максимальная грузоподъёмность в кг.
        public double GetMaxCarryWeight()
        {
            return EffectCalculator.GetCarryWeight(this);
        }

        // Текущий вес: надетое вместе с содержимым карманов и рук.
        public double CurrentWeight => Equipment.TotalWeight;

        // Сколько ещё можно поднять.
        public double FreeWeight => GetMaxCarryWeight() - CurrentWeight;

        public bool IsOverloaded() => CurrentWeight > GetMaxCarryWeight();

        // Подобрать с проверкой веса и места. Возвращает, сколько удалось взять.
        public int PickUp(ItemData item)
        {
            if (item.IsFixed || item.Quantity <= 0) return 0;

            double unit = item.TotalWeight / item.Quantity;
            int byWeight = unit > 0
                ? (int)Math.Floor((FreeWeight + 0.0001) / unit)
                : item.Quantity;

            int allowed = Math.Min(item.Quantity, Math.Max(0, byWeight));
            if (allowed <= 0) return 0;

            return Inventory.Add(item.Clone(allowed));
        }

        public int PickUp(string id, int quantity = 1)
        {
            int placed = 0;
            foreach (var item in ItemDatabase.CreateMany(id, quantity))
                placed += PickUp(item);
            return placed;
        }

        // Выдать предмет (сюжет, лут). Место нужно, вес — нет.
        public int Give(string id, int quantity = 1)
        {
            int placed = 0;
            foreach (var item in ItemDatabase.CreateMany(id, quantity))
                placed += Inventory.Add(item);
            return placed;
        }

        // Надеть конкретный экземпляр из кармана или руки.
        public bool TryEquip(ItemData item)
        {
            if (!item.CanEquip) return false;
            if (!Inventory.ExtractInstance(item)) return false;

            var previous = Equipment.Get(item.Slot);
            if (previous != null)
            {
                Equipment.Unequip(item.Slot);
                if (Inventory.Add(previous) == 0)
                {
                    Equipment.Equip(item.Slot, previous);   // откат
                    Inventory.Add(item);
                    return false;
                }
            }

            Equipment.Equip(item.Slot, item);
            return true;
        }

        // Снять. Предмет вместе с содержимым идёт в карманы или руки.
        public bool TryUnequip(EquipmentSlot slot)
        {
            var item = Equipment.Get(slot);
            if (item == null) return false;

            Equipment.Unequip(slot);
            if (Inventory.Add(item) == 0)
            {
                Equipment.Equip(slot, item);   // откат
                return false;
            }

            return true;
        }

        // Подсчёт суммы очков черт (положительные - отрицательные).
        public int CalculateTraitPoints()
        {
            int positive = PositiveTraits.Sum(t => t.Cost);
            int negative = NegativeTraits.Sum(t => t.Cost);
            return positive - negative;
        }

        // Проверка: укладываемся в лимит сложности?
        public bool IsWithinDifficultyLimit()
        {
            return CalculateTraitPoints() <= (int)Difficulty;
        }

        // Положение в мире.
        public Location? CurrentLocation { get; set; }
        public string CurrentZoneId { get; set; } = string.Empty;

        // Время в минутах от начала симуляции. Старт — 08:00 первого дня.
        public int TotalMinutes { get; set; } = 8 * 60;

        public int TotalHours => TotalMinutes / 60;
        public int Day => TotalMinutes / (24 * 60) + 1;
        public int Hour => (TotalMinutes / 60) % 24;
        public int Minute => TotalMinutes % 60;

        public Zone? CurrentZone => CurrentLocation?.FindZone(CurrentZoneId);
    }
}